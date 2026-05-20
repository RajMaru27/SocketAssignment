# TCP Socket Assignment

## Project Overview
This project is a TCP Client-Server application developed using .NET 10.

The application demonstrates socket programming, asynchronous communication, encryption/decryption, and clean code structure using Service and Repository patterns.

The client sends a request to the server in the format:

SetA-One

The server processes the request, checks predefined dictionary data, and sends current timestamps based on the mapped value.

If no matching data is found, the server returns:
EMPTY

---

## Technologies Used
- .NET 10
- TCP Sockets
- Async/Await
- AES Encryption
- C#

---

## Features
- TCP Client-Server Communication
- Multiple Client Handling
- AES Encryption & Decryption
- Input Validation
- Service & Repository Pattern
- Asynchronous Processing

---

## Project Structure

SocketAssignment
 ├── ServerApp
 │     ├── Repositories
 │     ├── Services
 │     ├── Helpers
 │     └── Program.cs
 │
 └── ClientApp
       ├── Helpers
       └── Program.cs

---

## Sample Inputs

### Valid Inputs
SetA-One
SetA-Two
SetB-Three

### Invalid Input
SetX-Test

---

## How It Works

1. Client connects to TCP server.
2. Client sends encrypted request.
3. Server decrypts and validates request.
4. Repository checks dictionary values.
5. Service generates timestamps based on mapped value.
6. Server encrypts response and sends it back.
7. Client decrypts and displays the response.

---

## How To Run

### Run Server
- Set ServerApp as Startup Project
- Press F5

### Run Client
- Set ClientApp as Startup Project
- Press F5

---

## Author
Raj Maru
