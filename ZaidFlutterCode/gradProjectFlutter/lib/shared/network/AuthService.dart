import 'dart:convert';
import 'package:blood_bank/models/users.dart';
import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:http/http.dart' as http;
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:blood_bank/models/visits.dart';
import 'package:blood_bank/models/banks_detail.dart';
import 'package:flutter/foundation.dart';

class AuthService {
  final FlutterSecureStorage storage = const FlutterSecureStorage();
  Map<String, dynamic> responseData = {};
  // 1. Define your backend address (Replace with your actual API URL later)
  static const String baseUrl =
      'https://d32fw80tw5v1f7.cloudfront.net'; //EDIT NEEDED: Replace with your actual backend URL

  Future<String?> getToken() async {
    debugPrint('Fetching token from secure storage...');
    return await storage.read(key: 'token');
  }

  Future<Map<String, dynamic>> login(String nationalID, String password) async {
    try {
      final response = await http.post(
        Uri.parse('$baseUrl/api/auth/login'),
        headers: {
          'Content-Type': 'application/json',
          'Accept': 'application/json',
        },
        body: jsonEncode({
          kIsWeb ? 'nationalID' : 'nationalID': nationalID,
          'password': password,
        }),
      );

      final decodedData = jsonDecode(response.body) as Map<String, dynamic>;

      debugPrint("Response from login: $decodedData");

      if (response.statusCode == 200) {
        responseData = decodedData;

        // Save JWT token
        if (decodedData['token'] != null) {
          await storage.write(key: 'token', value: decodedData['token']);
          final savedToken = await storage.read(key: 'token');

          debugPrint('Token saved successfully: ${savedToken != null}');
        } else {
          debugPrint('Backend did not return a token!');
        }

        return responseData;
      } else {
        final String errorMessage =
            decodedData['message'] ?? 'Invalid credentials';

        throw errorMessage;
      }
    } catch (e) {
      if (e is String) {
        rethrow;
      }

      throw 'Cannot connect to server. Check your internet connection.';
    }
  }

  Future<void> logout() async {
    debugPrint('Logging out: Deleting token from secure storage...');
    await storage.delete(key: 'token');
    debugPrint('Token deleted successfully.');
  }

  Future<Map<String, dynamic>> getUserProfile() async {
    final token = await getToken();

    if (token == null) {
      debugPrint('Token is null. User might not be logged in.');
      throw Exception('Token is null');
    }

    final response = await http.get(
      Uri.parse('$baseUrl/api/Auth/register'),
      headers: {'Authorization': 'Bearer $token', 'Accept': 'application/json'},
    );

    debugPrint(
      '"getUserProfile function "PROFILE STATUS: ${response.statusCode}',
    );
    debugPrint('"getUserProfile function "PROFILE BODY: ${response.body}');

    if (response.statusCode == 200) {
      debugPrint('Profile fetched successfully.');
      return jsonDecode(response.body) as Map<String, dynamic>;
    }
    else {
      debugPrint(
        'Failed to fetch profile. Status code: ${response.statusCode}, Body: ${response.body}',
      );
      throw Exception('Profile request failed');
    }

    
  }

  Future<void> saveUserData(Map<String, dynamic> user) async {
    await storage.write(key: 'fullName', value: user['fullName']);

    await storage.write(
      key: 'bloodUnitsBalance',
      value: user['bloodUnitsBalance'].toString(),
    );
  }

  Future<double> fetchCredit() async {
    final token = await storage.read(key: 'token');
    final response = await http.get(
      Uri.parse('${AuthService.baseUrl}/api/Wallet/credit'),
      headers: {
        'Content-Type': 'application/json',
        'Authorization':
            'Bearer $token', //EDIT NEEDED: fetch token from secure storage
        // JWT token can be added here if needed for authentication
      },
    );
    if (response.statusCode == 200) {
      final pageData = jsonDecode(response.body);
      return pageData['credit'].toDouble();
      // Process the data as needed
    } else {
      throw Exception('Failed to fetch credit amount');
    }
  }

  /* EDIT NEEDED: when the backend is ready, uncomment this function to fetch visits
  Future<List<Visit>> fetchVisits() async {
    final token = await storage.read(key: 'token');
    final response = await http.get(
      Uri.parse(apiEndpoint('/donations/visits', '${AuthService.baseUrl}/api/user/visits')),
      headers: {
        'Content-Type': 'application/json',
        'Authorization':
            'Bearer $token', //EDIT completed: fetch token from secure storage
        // JWT token can be added here if needed for authentication
      },
    );
    if (response.statusCode == 200) {
      final visitData = jsonDecode(response.body);
      return (visitData['visits'] as List)
          .map((visit) => Visit.fromJson(visit))
          .toList();
      // Process the data as needed
    } else {
      print('STATUS CODE: ${response.statusCode}');
      print('RESPONSE BODY: ${response.body}');
      throw Exception('Failed to fetch visits: ${response.statusCode}');
    }
  }*/
  //EDIT NEEDED: Temporary mock function to simulate fetching visits
  ////
  ////all dummy functions are for testing purposes only, they will be removed when the backend is ready
  Future<List<Visit>> dummyFetchVisits() async {
    await Future.delayed(const Duration(seconds: 1)); // Simulate network delay
    return [
      Visit(
        id: '1',
        visitDate: DateTime.now().subtract(const Duration(days: 1)),
        visitType: 'Blood Donation',
        visitLocation: 'City Hospital',
        visitStatus: 'Completed',
      ),
      Visit(
        id: '2',
        visitDate: DateTime.now().subtract(const Duration(days: 180)),
        visitType: 'Blood Test',
        visitLocation: 'Health Clinic',
        visitStatus: 'Pending',
      ),
    ];
  }

  static List<String> fetchLastSixMonths() {
    DateTime now = DateTime.now();
    List<String> months = [];
    List<String> monthsNames = [
      'Jan',
      'Feb',
      'Mar',
      'Apr',
      'May',
      'Jun',
      'Jul',
      'Aug',
      'Sep',
      'Oct',
      'Nov',
      'Dec',
    ];
    for (int i = 5; i >= 0; i--) {
      int monthIndex = (now.month - i - 1) % 12;
      if (monthIndex < 0) {
        monthIndex += 12;
      }
      months.add(monthsNames[monthIndex]);
    }
    return months;
  }
}

Future<List<BanksDetails>> fetchBanks() async {
  try {
    final String banksJson = await rootBundle.loadString(
      'assets/data/banks_dummy.json',
    );

    final List<dynamic> jsonData = jsonDecode(banksJson);

    final List<BanksDetails> banksData = jsonData
        .map((json) => BanksDetails.fromJson(json))
        .toList();

    return banksData;
  } catch (e) {
    print('Error loading banks data: $e');
    rethrow;
  }
}

Future<List<Users>> dummyFetchUsers() async {
  try {
    final String usersJson = await rootBundle.loadString(
      'assets/data/user_dummy.json',
    );

    final List<dynamic> jsonData = jsonDecode(usersJson);

    final List<Users> usersData = jsonData
        .map((json) => Users.fromJson(json))
        .toList();

    return usersData;
  } catch (e) {
    print('Error loading users data: $e');
    rethrow;
  }
}
