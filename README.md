# Blazor JWT Authentication System

This project implements a JWT (JSON Web Token) authentication system using Blazor WebAssembly as the client application and ASP.NET Core Web API as the backend service.

The system is designed to demonstrate a secure authentication flow that includes user registration, login attempt limitation, automatic lock screen after multiple failed attempts, and page authorization using JWT.

## Architecture

The solution consists of two main projects:

* **UserAuthClient**
  Blazor WebAssembly application responsible for the user interface and client-side authentication handling.

* **UserAuthApi**
  ASP.NET Core Web API that manages user data, authentication logic, JWT generation, and security rules.

This architecture follows a client–server model commonly used in modern web applications.

## Features

* User registration
* JWT-based login authentication
* Login attempt limitation
* Automatic lock screen after multiple failed logins
* Protected pages using authorization
* Token storage and validation
* Secure communication between client and API

## Technologies Used

* Blazor WebAssembly
* ASP.NET Core Web API
* JSON Web Token (JWT)
* C#
* Entity Framework Core
* RESTful API

## Purpose

This project was developed to simulate real-world authentication mechanisms and demonstrate how JWT can be implemented in a Blazor WebAssembly and Web API architecture.

It follows a structured authentication flow based on system analysis and design principles.

## How to Run

1. Run **UserAuthApi** first.
2. Run **UserAuthClient**.
3. Register a new user.
4. Test the login, failed attempts, lock screen, and protected pages.
