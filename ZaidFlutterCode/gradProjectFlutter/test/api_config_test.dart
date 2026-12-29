import 'package:blood_bank/shared/network/api_config.dart';
import 'package:flutter_test/flutter_test.dart';

void main() {
  test('normalizes origins and API bases without duplicating the prefix', () {
    expect(normalizeApiBase('/api/'), '/api');
    expect(normalizeApiBase('https://example.com/'), 'https://example.com/api');
    expect(normalizeApiBase('https://example.com/api/'), 'https://example.com/api');
  });
  test('only web uses the configured base', () {
    expect(apiBaseForPlatform(true, ''), '/api');
    expect(apiBaseForPlatform(true, 'https://example.com/api/'), 'https://example.com/api');
    expect(apiBaseForPlatform(false, ''), 'https://localhost:5188');
    expect(apiBaseForPlatform(false, 'https://example.com'), 'https://localhost:5188');
  });
}
