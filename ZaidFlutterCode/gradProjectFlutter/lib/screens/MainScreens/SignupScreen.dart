import 'dart:convert';
import 'package:flutter/foundation.dart';

import 'package:flutter/material.dart';
import 'package:blood_bank/shared/styles/components.dart';
import 'package:blood_bank/shared/styles/constants.dart';
import 'package:blood_bank/shared/network/AuthService.dart'; // Adjust path as needed
import 'package:http/http.dart' as http;
import 'package:intl/intl.dart';

class SignupScreen extends StatefulWidget {
  const SignupScreen({super.key});

  @override
  State<SignupScreen> createState() => _SignupScreenState();
}

class _SignupScreenState extends State<SignupScreen> {
  //variables / constants here
  final nationalIDController = TextEditingController();
  final passwordController = TextEditingController();
  final confirmPasswordController = TextEditingController();
  final emailController = TextEditingController();
  final phoneNumberController = TextEditingController();
  final dateController = TextEditingController();
  final firstNameController = TextEditingController();
  final lastNameController = TextEditingController();
  final formKey = GlobalKey<FormState>();
  bool isPassword = true;
  String? selectedGender;
  final AuthService myAuthService = AuthService();

  Future<void> signUp() async {
    final selectedDate = DateFormat('dd/MM/yyyy').parse(dateController.text);

    final formattedDate = selectedDate.toUtc().toIso8601String();

    final response = await http.post(
      Uri.parse('${AuthService.baseUrl}${kIsWeb ? '' : '/api'}/auth/register'),
      headers: {
        'Content-Type': 'application/json',
        'Accept': 'application/json',
      },
      body: jsonEncode({
        'firstName': firstNameController.text.trim(),
        'lastName': lastNameController.text.trim(),
        'gender': selectedGender, // Must be an integer
        'nationalID': nationalIDController.text.trim(),
        'email': emailController.text.trim(),
        'phone': phoneNumberController.text.trim(),
        'date': formattedDate,
        'password': passwordController.text,
        'passwordConfirm': confirmPasswordController.text,
      }),
    );

    debugPrint('Signup status: ${response.statusCode}');
    debugPrint('Signup response: ${response.body}');

    if (response.statusCode == 201 || response.statusCode == 200) {
      if (!mounted) return;
      debugPrint('Signup successful: ${response.body}');
      Navigator.pop(context);
    } else {
      throw Exception('Signup failed: ${response.body}');
    }
  }

  //@override dispose
  @override
  void dispose() {
    nationalIDController.dispose();
    emailController.dispose();
    passwordController.dispose();
    confirmPasswordController.dispose();
    phoneNumberController.dispose();
    dateController.dispose();
    firstNameController.dispose();
    lastNameController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return LayoutBuilder(
      builder: (context, constraints) {
        final isWide = constraints.maxWidth >= 600;
        return Container(
          constraints: const BoxConstraints.expand(),
          decoration: BoxDecoration(
            image: DecorationImage(
              image: const AssetImage(donorBackgroundImage2),
              fit: BoxFit.cover,
              colorFilter: ColorFilter.mode(
                Colors.black.withValues(alpha: 0.5),
                BlendMode.darken,
              ),
            ),
          ),
          child: Scaffold(
            backgroundColor: Colors.transparent,
            appBar: AppBar(
              backgroundColor: mainColor,
              centerTitle: true,
              title: Text("Sign UP"),
            ),

            body: Center(
              child: SingleChildScrollView(
                padding: isWide ? const EdgeInsets.all(24) : EdgeInsets.zero,
                child: Center(
                  child: ConstrainedBox(
                    constraints: BoxConstraints(
                      maxWidth: isWide ? 700 : double.infinity,
                    ),
                    child: DefaultCard(
                      padding: const EdgeInsets.all(20),
                      color: Colors.white,
                      child: Padding(
                        padding: isWide
                            ? const EdgeInsets.all(32)
                            : EdgeInsets.zero,
                        child: Form(
                          key: formKey,
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.center,
                            children: [
                              MainLogo(),
                              Text(
                                "Sign Up",
                                style: isWide
                                    ? const TextStyle(
                                        fontSize: 24,
                                        fontWeight: FontWeight.bold,
                                      )
                                    : null,
                              ),
                              SizedBox(
                                height: isWide
                                    ? 20
                                    : MediaQuery.of(context).size.height * 0.04,
                              ),
                              Row(
                                children: [
                                  Expanded(
                                    child: DefaultFormField(
                                      textControl: firstNameController,
                                      label: 'first name',
                                      prefix: Icons.sort_by_alpha,
                                      validate: (value) {
                                        if (value == null || value.isEmpty) {
                                          return 'field cannot be empty';
                                        }
                                        return null;
                                      },
                                      type: TextInputType.text,
                                    ),
                                  ),
                                  ///////
                                  SizedBox(
                                    width: isWide
                                        ? 16
                                        : MediaQuery.of(context).size.width *
                                              0.04,
                                  ),
                                  //////
                                  Expanded(
                                    child: DefaultFormField(
                                      textControl: lastNameController,
                                      label: 'last name',
                                      prefix: Icons.eighteen_mp,
                                      validate: (value) {
                                        if (value == null || value.isEmpty) {
                                          return 'field cannot be empty';
                                        }
                                        return null;
                                      },
                                      type: TextInputType.text,
                                    ),
                                  ),
                                ],
                              ),
                              /////////
                              SizedBox(
                                height: isWide
                                    ? 20
                                    : MediaQuery.of(context).size.height * 0.04,
                              ),
                              /////////////
                              DropdownButtonFormField<String>(
                                decoration: const InputDecoration(
                                  labelText: "Gender",
                                  border: OutlineInputBorder(),
                                ),
                                initialValue: selectedGender,
                                items: const [
                                  DropdownMenuItem(
                                    value: "0",
                                    child: Text("male"),
                                  ),
                                  DropdownMenuItem(
                                    value: "1",
                                    child: Text("female"),
                                  ),
                                ],

                                onChanged: (value) {
                                  setState(() {
                                    selectedGender = value;
                                  });
                                },
                              ),
                              ///////
                              SizedBox(
                                height: isWide
                                    ? 20
                                    : MediaQuery.of(context).size.height * 0.04,
                              ),
                              DefaultFormField(
                                textControl: nationalIDController,
                                label: "enter your national ID",
                                prefix: Icons.numbers,
                                validate: (value) {
                                  if (value == null || value.isEmpty) {
                                    return 'field cannot be empty';
                                  }
                                  return null;
                                },
                                type: TextInputType.number,
                              ),
                              //////
                              SizedBox(
                                height: isWide
                                    ? 20
                                    : MediaQuery.of(context).size.height * 0.04,
                              ),
                              DefaultFormField(
                                textControl: dateController,
                                label: "enter your birth date",
                                prefix: Icons.calendar_month,
                                validate: (value) {
                                  if (value == null || value.isEmpty) {
                                    return 'field cannot be empty';
                                  }
                                  return null;
                                },
                                type: TextInputType.datetime,
                                hintText: "dd/MM/yyyy",
                                onTap: () =>
                                    showDatePicker(
                                      context: context,
                                      initialDate: DateTime.now(),
                                      firstDate: DateTime(1900),
                                      lastDate: DateTime.now(),
                                    ).then((selectedDate) {
                                      if (selectedDate != null) {
                                        final formattedDate = DateFormat(
                                          'dd/MM/yyyy',
                                        ).format(selectedDate);
                                        dateController.text = formattedDate;
                                      }
                                    }),
                              ),

                              //////
                              SizedBox(
                                height: isWide
                                    ? 20
                                    : MediaQuery.of(context).size.height * 0.04,
                              ),
                              DefaultFormField(
                                textControl: emailController,
                                label: "enter your Email",
                                prefix: Icons.email,
                                validate: (value) {
                                  if (value == null || value.isEmpty) {
                                    return 'field cannot be empty';
                                  }
                                  return null;
                                },
                                type: TextInputType.emailAddress,
                              ),
                              ////////
                              SizedBox(
                                height: isWide
                                    ? 20
                                    : MediaQuery.of(context).size.height * 0.04,
                              ),
                              DefaultFormField(
                                textControl: phoneNumberController,
                                label: "enter your phone number",
                                prefix: Icons.phone,
                                validate: (value) {
                                  if (value == null || value.isEmpty) {
                                    return 'field cannot be empty';
                                  }
                                  return null;
                                },
                                type: TextInputType.phone,
                              ),
                              ////////////
                              SizedBox(
                                height: isWide
                                    ? 20
                                    : MediaQuery.of(context).size.height * 0.04,
                              ),

                              DefaultFormField(
                                isPassword: isPassword,
                                textControl: passwordController,
                                label: "enter your password",
                                prefix: Icons.password_sharp,
                                validate: (value) {
                                  if (value == null || value.isEmpty) {
                                    return 'field cannot be empty';
                                  }
                                  return null;
                                },
                                type: TextInputType.visiblePassword,
                                suffix: isPassword
                                    ? Icons.visibility_off
                                    : Icons.visibility,
                                suffixPressed: () {
                                  setState(() {
                                    isPassword = !isPassword;
                                  });
                                },
                              ),
                              /////////////////
                              SizedBox(
                                height: isWide
                                    ? 20
                                    : MediaQuery.of(context).size.height * 0.04,
                              ),
                              ////////////////
                              DefaultFormField(
                                isPassword: isPassword,
                                textControl: confirmPasswordController,
                                label: "enter your password again",
                                prefix: Icons.password_sharp,
                                validate: (value) {
                                  if (value == null || value.isEmpty) {
                                    return 'field cannot be empty';
                                  }
                                  return null;
                                },
                                type: TextInputType.visiblePassword,
                                suffix: isPassword
                                    ? Icons.visibility_off
                                    : Icons.visibility,
                                suffixPressed: () {
                                  setState(() {
                                    isPassword = !isPassword;
                                  });
                                },
                              ),
                              //////
                              /////////////////
                              SizedBox(
                                height: isWide
                                    ? 20
                                    : MediaQuery.of(context).size.height * 0.04,
                              ),
                              SizedBox(
                                height: isWide ? 48 : null,
                                child: DefaultButton(
                                  width: isWide ? 320 : double.infinity,
                                  buttonText: "Create account",
                                  function: () async {
                                    if (formKey.currentState!.validate()) {
                                      try {
                                        await signUp();
                                      } catch (error) {
                                        if (mounted) {
                                          debugPrint("Signup error: $error");
                                          ScaffoldMessenger.of(
                                            context,
                                          ).showSnackBar(
                                            SnackBar(
                                              backgroundColor:
                                                  Colors.red.shade700,
                                              behavior:
                                                  SnackBarBehavior.floating,
                                              duration: const Duration(
                                                seconds: 4,
                                              ),
                                              content: Row(
                                                children: [
                                                  const Icon(
                                                    Icons.error_outline,
                                                    color: Colors.white,
                                                  ),
                                                  const SizedBox(width: 12),
                                                  Expanded(
                                                    child: Text(
                                                      error.toString(),
                                                      style: const TextStyle(
                                                        color: Colors.white,
                                                        fontWeight:
                                                            FontWeight.bold,
                                                      ),
                                                    ),
                                                  ),
                                                ],
                                              ),
                                            ),
                                          );
                                        }
                                      }
                                    }
                                  },
                                ),
                              ),
                            ],
                          ),
                        ),
                      ),
                    ),
                  ),
                ),
              ),
            ),
          ),
        );
      },
    );
  }
}

/*
*
* Row(
                    children: [
                      Expanded(
                        child: RadioGroup<String>(
                          onChanged: (value) {
                            setState(() {
                              selectedGender = value;
                            });
                          },
                          groupValue: selectedGender,
                          child: Row(
                            children: [
                              Expanded(
                                child: RadioListTile<String>(
                                  value: "male",
                                  title: Text("male"),
                                ),
                              ),
                              Expanded(
                                child: RadioListTile<String>(
                                  value: "female",
                                  title: Text("female"),
                                ),
                              ),
                            ],
                          ),
                        ),
                      ),
                    ],
                  ),
* */
