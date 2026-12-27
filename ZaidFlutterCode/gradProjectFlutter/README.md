# blood_bank

The web build uses the same origin under `/api` by default. Override it with
`flutter build web --dart-define=API_BASE_URL=https://example.com` (an origin
or a URL ending in `/api`). For Docker builds, pass
`--build-arg API_BASE_URL=https://example.com` if needed. Mobile URL behavior
is unchanged and does not use this override.

graduation project

## Getting Started

This project is a starting point for a Flutter application.

A few resources to get you started if this is your first Flutter project:

- [Lab: Write your first Flutter app](https://docs.flutter.dev/get-started/codelab)
- [Cookbook: Useful Flutter samples](https://docs.flutter.dev/cookbook)

For help getting started with Flutter development, view the
[online documentation](https://docs.flutter.dev/), which offers tutorials,
samples, guidance on mobile development, and a full API reference.
