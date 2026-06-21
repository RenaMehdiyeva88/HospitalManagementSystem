# Hospital Management System - UI Layer Documentation

## Overview
A comprehensive Razor Pages-based UI for managing hospital operations including patients, doctors, appointments, and departments.

## Project Structure

### Pages

#### Home
- **Index.cshtml / Index.cshtml.cs** - Dashboard home page with quick navigation to all modules

#### Patients Management
- **Pages/Patients/Index.cshtml** - List all patients with search functionality
- **Pages/Patients/Details.cshtml** - View patient details
- **Pages/Patients/Create.cshtml** - Add new patient
- **Pages/Patients/Edit.cshtml** - Update patient information
- **Pages/Patients/Delete.cshtml** - Confirm and delete patient

#### Doctors Management
- **Pages/Doctors/Index.cshtml** - List all doctors with search functionality by name or specialization

#### Departments Management
- **Pages/Departments/Index.cshtml** - Display all departments in card view with department details

#### Appointments Management
- **Pages/Appointments/Index.cshtml** - List all appointments with date, patient, doctor, and status

#### Error Handling
- **Pages/Error.cshtml** - Error page for handling application errors

### Shared Components
- **Pages/Shared/_Layout.cshtml** - Master layout with navigation bar, footer, and Bootstrap integration
- **Pages/_ViewStart.cshtml** - Specifies the layout file for all pages
- **Pages/_ViewImports.cshtml** - Global using statements and tag helpers

## Features

### UI Technologies
- **Framework**: Razor Pages (.NET 8)
- **Styling**: Bootstrap 5.3.0
- **Icons**: Unicode emoji for visual indicators

### Navigation
- Top navigation bar with links to all modules
- Quick action buttons (Add, Edit, Delete, View)
- Search functionality on Patients and Doctors pages
- Breadcrumb-style navigation

### Forms
- Type-safe form binding with asp-for tag helpers
- Bootstrap form styling with validation support
- Drop-down menus for enumerations (Gender, Blood Type)
- Date and time pickers for appointments

### Tables & Display
- Responsive data tables with hover effects
- Status badges with color coding
- Card-based layouts for departments
- Action buttons for CRUD operations

## Dependencies

### NuGet Packages
- Microsoft.EntityFrameworkCore.Design (8.0.27)
- Bootstrap 5.3.0 (via CDN)

### Project References
- HospitalManagementSystem.BLL (Business Logic Layer)

## Service Integration

The UI layer integrates with the following services:
- `IPatientService` - Patient operations
- `IDoctorService` - Doctor operations
- `IAppointmentService` - Appointment management
- `IDepartmentService` - Department information

## How to Use

### Running the Application
1. Build the solution
2. Start the UI project (HospitalManagementSystem.UI)
3. Navigate to the local URL (typically https://localhost:7xxx)
4. Use the navigation bar to access different modules

### Viewing Data
- Home page provides quick access to all modules
- Each module (Patients, Doctors, etc.) has a list view showing all records
- Click on individual records to view details
- Use search functionality to filter records

### Managing Data
- Click "Add New" button to create new records
- Click "Edit" to modify existing records
- Click "Delete" to remove records (with confirmation)
- All forms include validation and error handling

## Styling Notes
- All pages use Bootstrap 5.3.0 via CDN
- Consistent color scheme: Dark navbar, Light background, Primary buttons
- Responsive design that works on mobile and desktop
- Cards and tables for better data presentation

## Future Enhancements
- Add authentication and authorization
- Implement pagination for large datasets
- Add advanced filtering options
- Include file upload for medical records
- Add charts and analytics dashboard
- Implement notifications and alerts
- Add print functionality for reports
