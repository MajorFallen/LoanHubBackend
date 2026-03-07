# Loan Offers Hub – Backend

This repository contains the backend API for the Loan Offers Hub platform.

The backend is responsible for handling user authentication, managing loan applications, integrating with simulated external loan provider APIs, and storing application data in a cloud database.

The system is designed as part of an academic project that simulates a financial services platform aggregating loan offers from multiple providers.

Note: All financial products, loan offers, and processing logic are simulated and used for educational purposes only.

---

## Live Demo

The application is available at:

https://loanhubfrontend.z1.web.core.windows.net/

---

## System Overview

The backend serves as the central component of the system and provides:

- REST API for the frontend application
- User authentication and account management
- Loan application processing
- Integration with simulated external loan provider APIs
- Data persistence in a cloud-hosted database
- Communication with email services

The backend works together with the frontend application built with React.

Frontend repository:
https://github.com/MajorFallen/LoanHubFrontend

---

## Features

### User Authentication

- User registration
- User login
- Google authentication
- Secure user session handling
- User accounts stored in the database

### Loan Processing

- Processing loan applications submitted by users
- Routing applications to:
  - simulated external loan provider APIs
  - internal loan processing logic
- Storing loan applications and their status

### Offer Aggregation

- Fetching loan offers from multiple simulated provider APIs
- Providing a unified response to the frontend

### Data Management

- User account storage
- Loan application storage
- Relationship between users and submitted loan applications

### Email Integration

- Sending email notifications related to loan applications

---

## Architecture

The system follows a typical web application architecture:

Frontend:
- React web application responsible for the user interface

Backend:
- REST API implemented in C# using .NET

Infrastructure:
- Cloud hosting using Microsoft Azure
- Azure SQL Database for data persistence

The backend exposes API endpoints consumed by the frontend and communicates with external services when required.

---

## Technologies

Backend:
- C#
- .NET Web API

Database:
- Azure SQL Database

Infrastructure:
- Microsoft Azure

Authentication:
- Google OAuth

Communication:
- REST API

---

## Example Responsibilities of the Backend

The backend handles operations such as:

- authenticating users
- storing and retrieving user data
- managing loan applications
- forwarding loan requests to external APIs
- handling internal loan processing
- communicating with cloud services
- providing structured API responses to the frontend

---

## Academic Project

This project was developed as part of a university assignment.

The goal of the project was to design and implement a cloud-based system that simulates a financial platform integrating multiple APIs, authentication mechanisms, and database storage.

---

## Disclaimer

This project is intended for educational purposes only.

All loan offers, financial processes, and provider integrations are simulated and do not represent real financial services.
