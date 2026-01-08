# Social Network API

A RESTful Web API representing a basic social network backend. This project demonstrates strict **N-Tier Architecture**, **Entity Framework Core (Code First)**, and standard **RESTful design principles**.

## Architecture

The solution is divided into three distinct layers to ensure separation of concerns and maintainability:

* **DAL (Data Access Layer):** Handles direct database interactions.
    * Implements the **Repository Pattern** and **Unit of Work** pattern.
    * Uses **Entity Framework Core** for ORM.
* **BLL (Business Logic Layer):** Contains the core application logic.
    * Implements **Service** classes (Facade pattern) to encapsulate logic.
    * Uses **DTOs** to transfer data between layers.
    * Handles validation and mapping.
* **PL (Presentation Layer):** The entry point for HTTP requests.
    * **ASP.NET Core Web API** Controllers.
    * Global **Middleware** for error handling.
    * **Swagger/OpenAPI** integration for documentation.

## Features

### Users
* **Registration:** Create new accounts securely (password handling logic included).
* **Authentication:** Basic login functionality returning user details.
* **Profile Management:** View profiles and update usernames via `PATCH` (Partial Update).
* **Search:** Find users by name or email.

### Friendships
* **Invite System:** Send friend requests to other users.
* **Status Management:** Accept or decline/delete requests.
* **Logic Enforcement:** Prevents duplicate requests or self-invites.

### Messaging
* **Private Chat:** Send messages between users.
* **Validation:** **Business Rule:** Users can only message accepted friends.
* **History:** Retrieve conversation dialogs between two users.

## Setup & Installation

1.  **Clone the repository**
    ```bash
    git clone [https://github.com/your-username/social-network-api.git](https://github.com/your-username/social-network-api.git)
    ```

2.  **Configure Database**
    Update the `ConnectionStrings` in `PL/appsettings.json` if necessary. Default uses `(localdb)\mssqllocaldb`.

3.  **Apply Migrations**
    Open the Package Manager Console (or terminal) and run:
    ```bash
    Update-Database -Project DAL -StartupProject PL
    ```
    *This will create the `SocialNetworkLabDB` database automatically.*

4.  **Run the Application**
    Set **PL** as the startup project and run (F5).
    * **Swagger UI** will launch automatically at `https://localhost:xxxx/swagger`.

## API Endpoints Overview

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **POST** | `/api/user/register` | Register a new user |
| **POST** | `/api/user/login` | Authenticate a user |
| **PATCH** | `/api/user/{id}` | Update a username |
| **POST** | `/api/friendship/invite` | Send a friend request |
| **DELETE** | `/api/friendship/{id}` | Remove a friend or decline a request |
| **POST** | `/api/messages` | Send a private message (Friends Only) |
| **GET** | `/api/messages` | Get chat history between two users |
