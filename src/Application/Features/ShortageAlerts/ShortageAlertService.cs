using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Specifications.ShortageAlerts;
using NetTopologySuite.Geometries;
using Application.Common;

namespace Application.Features.ShortageAlerts;

public class ShortageAlertService : IShortageAlertService
{
    private readonly IUnitOfWork _unitOfWork;

    public ShortageAlertService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ShortageAlertResponseDto>> BroadcastShortageAlertAsync(
        Guid staffId,
        CreateShortageAlertDto dto,
        CancellationToken ct = default)
    {
        if (dto.RadiusKm <= 0)
            return Result<ShortageAlertResponseDto>.Failure("Search radius must be greater than zero.");

        if (dto.RequiredUnits <= 0)
            return Result<ShortageAlertResponseDto>.Failure("Required units must be greater than zero.");

        if (!Enum.TryParse<BloodType>(dto.BloodType, ignoreCase: true, out var requiredBloodType))
            return Result<ShortageAlertResponseDto>.Failure($"Invalid blood type: '{dto.BloodType}'.");

        // 1. Verify caller is an authorized HospitalAdmin or BloodBankAdmin
        var staffMember = await _unitOfWork.Users.GetByIdAsync(staffId);
        if (staffMember is null)
            return Result<ShortageAlertResponseDto>.NotFound("Authenticated staff member was not found.");

        if (staffMember.Role is not (UserRole.HospitalAdmin or UserRole.BloodBankAdmin))
            return Result<ShortageAlertResponseDto>.Conflict("Only HospitalAdmin or BloodBankAdmin can broadcast shortage alerts.");

        // 2. Retrieve center coordinates from the staff member's organization
        var centerPoint = await GetOrganizationCenterAsync(staffMember, ct);
        if (centerPoint is null)
            return Result<ShortageAlertResponseDto>.Failure("Authenticated staff member is not linked to a valid hospital or blood bank.");

        // 3. Query active, eligible donors within RadiusKm
        var compatibleTypes = GetCompatibleDonorBloodTypes(requiredBloodType);
        double radiusInMeters = dto.RadiusKm * 1000.0;

        var spec = new EligibleDonorsByProximitySpec(centerPoint, radiusInMeters, compatibleTypes);
        var matchingDonors = await _unitOfWork.Users.ListAsync(spec);

        // 4. Create a Notification entity for each matching donor
        foreach (var donor in matchingDonors)
        {
            var notification = new Notification
            {
                Type = NotificationType.ShortageAlert
            };
            notification.SendNotificationForUser(donor.Id, dto.Title, dto.Message);

            await _unitOfWork.Notifications.AddAsync(notification, ct);
        }

        await _unitOfWork.SaveChangesAsync();

        var response = new ShortageAlertResponseDto(
            AlertId: Guid.NewGuid(),
            BloodType: dto.BloodType,
            RequiredUnits: dto.RequiredUnits,
            RadiusKm: dto.RadiusKm,
            DonorsNotifiedCount: matchingDonors.Count,
            CreatedAtUtc: DateTime.UtcNow
        );

        return Result<ShortageAlertResponseDto>.Success(response);
    }
    private async Task<Point?> GetOrganizationCenterAsync(User staffMember, CancellationToken ct)
    {
        if (staffMember.Role == UserRole.HospitalAdmin)
        {
            if (!staffMember.HospitalId.HasValue)
                return null;

            var hospital = await _unitOfWork.Hospitals.GetByIdAsync(staffMember.HospitalId.Value);
            return hospital?.Location?.Coordinates;
        }

    if (!staffMember.BloodBankId.HasValue)
        return null;

        var bloodBank = await _unitOfWork.BloodBanks.GetByIdAsync(staffMember.BloodBankId.Value);
        return bloodBank?.Location?.Coordinates;
    }
    public async Task<Result<IReadOnlyList<NotificationResponseDto>>> GetUserNotificationsAsync(
    Guid userId,
    CancellationToken ct = default)
{
    var spec = new NotificationsByUserSpec(userId);
    var notifications = await _unitOfWork.Notifications.ListAsync(spec, ct);

    var response = notifications
        .Select(n => new NotificationResponseDto(
            Id: n.Id,
            Title: n.Title,
            Message: n.Message,
            Type: "ShortageAlert",
            CreatedAtUtc: n.CreatedAtUtc,
            IsRead: n.IsRead
        ))
        .ToList();

    return Result<IReadOnlyList<NotificationResponseDto>>.Success(response);
}

    public async Task<Result<bool>> MarkNotificationAsReadAsync(
        Guid userId,
        Guid notificationId,
        CancellationToken ct = default)
    {
        var notification = await _unitOfWork.Notifications.GetByIdAsync(notificationId)
            ?? throw new KeyNotFoundException("Notification not found.");


        notification.IsRead = true;
        await _unitOfWork.SaveChangesAsync();

        return Result<bool>.Success(true);
    }

    private static IReadOnlyCollection<BloodType> GetCompatibleDonorBloodTypes(BloodType recipientType) =>
        recipientType switch
        {
            BloodType.ONegative => new[] { BloodType.ONegative },
            BloodType.OPositive => new[] { BloodType.ONegative, BloodType.OPositive },
            BloodType.ANegative => new[] { BloodType.ONegative, BloodType.ANegative },
            BloodType.APositive => new[] { BloodType.ONegative, BloodType.OPositive, BloodType.ANegative, BloodType.APositive },
            BloodType.BNegative => new[] { BloodType.ONegative, BloodType.BNegative },
            BloodType.BPositive => new[] { BloodType.ONegative, BloodType.OPositive, BloodType.BNegative, BloodType.BPositive },
            BloodType.ABNegative => new[] { BloodType.ONegative, BloodType.ANegative, BloodType.BNegative, BloodType.ABNegative },
            BloodType.ABPositive => Enum.GetValues<BloodType>(),
            _ => new[] { recipientType }
        };
}