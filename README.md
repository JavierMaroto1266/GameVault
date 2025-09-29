# GameVault
A simple full-stack web application for managing game collections and users, built with Blazor and ASP.NET Core.

## About
This is my first full-stack project where I learned how to build a complete web application from scratch. It demonstrates basic CRUD operations for managing games and users.

## What It Does
- Add, edit, and delete games from a collection
- Manage users with full create, read, update, delete operations
- Simple and clean user interface
- Basic form validation

## Technologies Used
- Blazor WebAssembly (frontend)
- ASP.NET Core Web API (backend) 
- Entity Framework Core
- SQL Server

## Project Structure
GameVault.API - Backend REST API
GameVault.UI - Blazor frontend
GameVault.Data - Database models
GameVault.Tests - Basic tests

## How to Run
1. Run the API:
   ```bash
   cd GameVault.API
   dotnet run
   ## How to Run
2. Run the UI (in a new terminal):
   ```bash
   cd GameVault.UI
   dotnet run
3. Open http://localhost:5235 in your browser
