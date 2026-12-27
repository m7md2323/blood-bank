import 'package:flutter/foundation.dart';

const _configuredBase = String.fromEnvironment('API_BASE_URL');

/// Accepts either an origin or a base ending in /api.
String normalizeApiBase(String base) {
  final trimmed = base.trim().replaceAll(RegExp(r'/+$'), '');
  return trimmed.endsWith('/api') ? trimmed : '$trimmed/api';
}

String apiBaseForPlatform(bool isWeb, String configuredBase) => isWeb
    ? normalizeApiBase(configuredBase.trim().isNotEmpty ? configuredBase : '/api')
    : 'https://localhost:5188';

final String apiBaseUrl = apiBaseForPlatform(kIsWeb, _configuredBase);

String apiEndpoint(String webPath, String mobileUrl) =>
    kIsWeb ? '$apiBaseUrl$webPath' : mobileUrl;
