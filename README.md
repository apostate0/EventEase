# EventEase - Blazor WebAssembly Application

EventEase is a comprehensive Blazor WebAssembly application designed to streamline event registration and attendance tracking. This project was developed using Microsoft Copilot as a coding assistant throughout the development process.

## Project Overview

EventEase provides a user-friendly interface for:
- Creating and managing event information
- Registering attendees for events
- Tracking attendance
- Managing user sessions

## Features

### 1. Event Card Component (Activity 1)
- **Location**: `Components/EventCard.razor`
- **Features**:
  - Two-way data binding for all fields
  - Input validation using Data Annotations
  - Real-time preview of event details
  - Fields include: Event Name, Description, Date, Location, and Capacity
- **Displayed on**: Home page (`Pages/Home.razor`)

### 2. Routing Functionality (Activity 2)
- **Implementation**: Configured in `App.razor` with Router component
- **Features**:
  - Client-side routing for navigation
  - 404 error handling for invalid routes
  - Navigation menu with active link highlighting
  - Routes:
    - `/` - Home page
    - `/register` - Registration page
    - `/attendance` - Attendance tracking page

### 3. Performance Optimizations (Activity 2)
- **Input Validation**:
  - Data Annotations validation on all forms
  - Real-time validation feedback
  - Required field validation
  - Range and length constraints
- **Routing Errors**:
  - NotFound component for invalid routes
  - Graceful error handling
  - User-friendly error messages

### 4. Advanced Features (Activity 3)

#### Registration Form
- **Location**: `Pages/Register.razor`
- **Features**:
  - Full form validation with Data Annotations
  - Fields: Name and Email
  - Real-time validation feedback
  - Navigation to attendance page upon successful registration

#### State Management for User Sessions
- **Location**: `Services/UserSessionService.cs`
- **Features**:
  - Session start/end functionality
  - Current user tracking
  - Session state persistence during navigation
  - Registered as Scoped service in `Program.cs`

#### Attendance Tracker
- **Location**: `Pages/Attendance.razor`
- **Features**:
  - Session-based user authentication
  - Attendance count tracking
  - User information display
  - Logout functionality
  - Session expiration handling

## Technology Stack

- **Framework**: .NET 9.0
- **UI Framework**: Blazor WebAssembly
- **Validation**: Data Annotations
- **Styling**: Bootstrap 5
- **Development Tool**: Microsoft Copilot

## Project Structure

```
EventEase/
├── Components/
│   └── EventCard.razor          # Event Card component with two-way binding
├── Layout/
│   ├── MainLayout.razor         # Main layout component
│   └── NavMenu.razor            # Navigation menu
├── Pages/
│   ├── Home.razor               # Home page with Event Card
│   ├── Register.razor           # Registration form
│   └── Attendance.razor         # Attendance tracker
├── Services/
│   └── UserSessionService.cs    # Session management service
├── Program.cs                    # Application startup and DI configuration
├── App.razor                     # Root component with routing
└── _Imports.razor               # Global using directives
```

## How Microsoft Copilot Assisted in Development

### Activity 1: Generating the Event Card Component

**Copilot Assistance:**
- Generated the foundational Event Card component structure with all required fields
- Implemented two-way data binding using `@bind-EventModel` pattern
- Created event model with Data Annotations for validation
- Suggested proper component parameter patterns for parent-child communication
- Added real-time preview functionality showing event details as user types

**Key Contributions:**
- Suggested using `EventCallback<T>` for proper two-way binding
- Recommended `EditForm` with `DataAnnotationsValidator` for validation
- Generated validation attributes (Required, StringLength, Range)
- Created preview section to demonstrate data binding working in real-time

### Activity 2: Debugging and Optimizing Routing

**Copilot Assistance:**
- Identified routing configuration issues in `App.razor`
- Suggested proper Router component setup with Found and NotFound handlers
- Generated 404 error handling component
- Recommended input validation patterns using Data Annotations
- Identified missing validation on forms and suggested fixes

**Key Contributions:**
- Fixed routing errors by properly configuring the Router component
- Added `FocusOnNavigate` for accessibility
- Suggested validation attributes for all input fields
- Recommended error handling patterns for better user experience
- Generated NotFound component with proper layout integration

### Activity 3: Advanced Features Implementation

**Copilot Assistance:**
- Generated Registration Form with complete validation logic
- Created UserSessionService for state management
- Suggested service registration patterns in Program.cs
- Generated Attendance Tracker with session validation
- Recommended proper dependency injection patterns

**Key Contributions:**
- Designed UserSessionService class with proper encapsulation
- Suggested Scoped service registration for session management
- Generated complete Registration form with EditForm and validation
- Created session expiration handling in Attendance page
- Recommended navigation patterns between pages using NavigationManager
- Suggested proper null checking and session validation patterns

### Overall Development Process

**Throughout all activities, Copilot helped with:**
1. **Code Generation**: Rapidly generated boilerplate code for components, services, and models
2. **Best Practices**: Suggested Blazor best practices for component design, state management, and routing
3. **Error Detection**: Identified common errors like missing service registrations, incorrect binding patterns
4. **Code Organization**: Recommended proper file structure and namespace organization
5. **Validation Patterns**: Generated comprehensive validation using Data Annotations
6. **Performance**: Suggested optimizations like proper service scoping and component lifecycle management

## Getting Started

### Prerequisites
- .NET 9.0 SDK or later
- A code editor (Visual Studio, VS Code, or Rider)

### Running the Application

1. Clone the repository:
```bash
git clone <repository-url>
cd EventEase
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Run the application:
```bash
dotnet run
```

4. Open your browser and navigate to the URL shown in the terminal (typically `https://localhost:5001` or `http://localhost:5000`)

## Assignment Requirements Checklist

- ✅ **GitHub Repository**: Project is ready for GitHub submission
- ✅ **Event Card Component**: Created with fields and two-way data binding
- ✅ **Routing Functionality**: Implemented and debugged with error handling
- ✅ **Performance Optimization**: Input validation and routing error handling implemented
- ✅ **Advanced Features**: 
  - ✅ Registration Form with validation
  - ✅ State management for user sessions
  - ✅ Attendance Tracker
- ✅ **Copilot Assistance Summary**: Documented above

## Future Enhancements

Potential improvements for future iterations:
- Database integration for persistent storage
- Multi-event support
- Admin dashboard
- Email notifications
- Export attendance reports
- Authentication and authorization
- Multi-user support

## License

This project is created for educational purposes as part of a learning assignment.

## Acknowledgments

This project was developed with assistance from Microsoft Copilot, demonstrating how AI-powered coding assistants can accelerate development and help implement best practices in Blazor WebAssembly applications.

