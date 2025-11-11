# Hospital Management System (HMS)

The Hospital Management System is a comprehensive, web-based application built using ASP.NET Core MVC and Entity Framework Core. It is designed to modernize and streamline essential hospital operations, providing an intuitive interface for managing patients, doctors, and appointments efficiently. All data is persisted using a lightweight SQLite database.

## ✨ Key Features

This system offers robust administrative and clinical workflow management tools with a modern interface.

- **Patient Management**: Provides full Create, Read, Update, and Delete (CRUD) functionality for patient records. This includes personal details, medical history tracking, and contact information.
- **Doctor Management**: Allows administrators to register and track doctor profiles. Details include specialization, contact information, and current status within the facility.
- **Appointment Scheduling**: Facilitates efficient scheduling, modification, and tracking of appointments. The system ensures proper patient-doctor associations and manages status updates (e.g., Pending, Confirmed, Completed).
- **Data Interactivity**: Users can dynamically sort and filter data across all main modules (Patients, Doctors, and Appointments) by various fields for quick data retrieval.
- **Secure Authentication**: The application uses ASP.NET Core Identity to provide secure, role-based access specifically designed for administrators.
- **Modern and Responsive UI**: The user interface is built using Bootstrap 5 and Font Awesome icons, ensuring a clean, professional appearance that works seamlessly on all device sizes (mobile, tablet, and desktop).

## 🛠️ Installation & Setup

These steps will guide you through setting up and running the Hospital Management System on your local computer for development or testing.

### Prerequisites

Before you start, make sure you have the following software installed:

- **.NET SDK 8.0 or higher**: This is essential for building and running the ASP.NET Core application.
- **Code Editor**: You will need a code editor like Visual Studio Code or Visual Studio 2022.
- **Git**: Required for cloning the project repository from the source.

### Step-by-Step Installation

1. **Clone the Repository**: Open your terminal or command prompt and clone the project:
   ```
   git clone https://github.com/yourusername/HospitalManagement.git
   cd HospitalManagement
   ```

2. **Restore Dependencies**: Navigate to the project folder and install all necessary NuGet packages, including Entity Framework Core:
   ```
   dotnet restore
   ```

3. **Database Initialization (SQLite)**:
   - **Verify Connection**: The application uses SQLite. Check the `appsettings.json` file to confirm the connection string is set correctly. The default configuration uses the file `HospitalManagement.db`.
   - **Run Migrations**: Execute the Entity Framework commands to create the database file and all required tables:
     ```
     dotnet ef database update
     ```

4. **Initial Admin Setup**:
   - The system uses ASP.NET Core Identity for administrator login.
   - For initial admin user:
     - Username: 'admin'
     - Password: 'admin'

## ▶️ Running the Application

You can choose one of the following methods to start the project.

### Method 1: Using .NET CLI (Recommended)

Open your terminal in the project's root directory.

Run the application, explicitly setting the host URL and port:
```
dotnet run --urls=http://localhost:5200
```

Once the output shows "Now listening on: http://localhost:5200", open your web browser and go to: http://localhost:5200.

Press Ctrl + C in the terminal to stop the application.

### Method 2: Using Visual Studio Code

Open the project folder in VS Code (`code .`).

Ensure the C# Dev Kit extension is installed to support debugging.

Press the F5 key or select the Run > Start Debugging menu option. The application will build and the browser will open automatically at the correct URL.

## 🚀 Usage Guide

Access the URL at http://localhost:5200.

Log in using the administrator credentials created in Step 4 (e.g., admin@hospital.com and your chosen password).

Use the main navigation menu to access the Patients, Doctors, and Appointments modules.

Use the provided buttons to perform all CRUD tasks (Add New, View/Edit, Delete).

Click on the column headers in the data tables to sort the lists instantly.

## 🤝 Contributing

We are always happy to see improvements and new features!

1. Fork the repository to your own GitHub account.
2. Create a new feature branch (`git checkout -b feature/new-amazing-feature`).
3. Commit your changes with clear messages (`git commit -m 'feat: Add description of new feature'`).
4. Push your changes to your feature branch (`git push origin feature/new-amazing-feature`).
5. Open a Pull Request to merge your work back into the main project.

## 📜 License

This project is licensed under the MIT License. You can find the full details in the separate LICENSE file in the repository.
