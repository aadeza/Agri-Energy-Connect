# Agri-Energy-Connect
Agri-Energy Connect connects farmers with green energy solutions, offering resources, a marketplace, and collaboration tools to promote sustainable agriculture.


Features
1. Database Development and Integration

Relational database to manage farmer profiles and products.

Sample data included to simulate real-world scenarios.

2. User Roles and Authentication

Farmer: Add products and view their own listings.

Employee: Add farmer profiles, view all products, and apply filters.

Secure login implemented with role-based access control.

3. Functional Features

For Farmers:

Add new products with details like name, category, and production date.

For Employees:

Add new farmer profiles.

View and filter products by criteria such as date range and type.

4. User Interface

Clean, intuitive, and user-friendly interface.

Responsive design for desktops, tablets, and smartphones.

5. Data Validation

Input validation to maintain accuracy and consistency.

Error-handling to prevent crashes and data corruption.

6. Development Process and Testing

Iterative development with testing of each feature.

User experience (UX) testing conducted with sample users where possible.

Setup Instructions

Prerequisites:

Visual Studio (latest version recommended)

SQL Server / SSMS

.NET framework installed

Clone the Repository:

git clone <repository-link>


Database Setup:

Open the provided SQL scripts in SSMS.

Execute scripts to create the database and populate sample data.

Update connection strings in the C# project as needed.

Build and Run the Prototype:

Open the solution file (.sln) in Visual Studio.

Build the project.

Run the application (F5) to launch in your browser.

User Roles and Functionality

Farmer:

Login and manage personal profile.

Add and view products.

Employee:

Login with employee credentials.

Add new farmer profiles.

View all products and filter by date range, category, or type.

Notes

The prototype demonstrates core functionalities of the Agri-Energy Connect platform.

Database scripts and sample data are included for demonstration purposes.

Designed with scalability in mind to support future development and enhancements.
