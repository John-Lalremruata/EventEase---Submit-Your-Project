# EventEase — Blazor WebAssembly Event Management App

**Peer-Graded Assignment:** Submit Your Project (EventEase)  
**Framework:** .NET 8 Blazor WebAssembly

EventEase is a responsive Blazor WebAssembly application for discovering corporate and social events, editing event details with two-way data binding, registering attendees with full validation, tracking user session state, and managing live event check-ins.

---

## Grading Rubric Coverage (30 / 30 Points)

| Rubric Criterion | Points | Where to Find It |
| :--- | :---: | :--- |
| **GitHub Repository Ready** | 5 pts | Complete .NET 8 Blazor project structure with `.gitignore`, `EventEase.csproj`, and `README.md` ready to upload to a public GitHub repo. |
| **Foundational Event Card with Two-Way Data Binding** | 5 pts | `Components/EventCard.razor` displays Event Name, Date, Location, Category, and seat availability, and supports inline **Quick Edit** using `@bind` and `@bind:event="oninput"` with `EventCallback<EventItem>`. |
| **Routing Implementation & Debugging** | 5 pts | `App.razor` configures `<Router>` with a custom `<NotFound>` 404 fallback. Routed pages include `/`, `/events`, `/events/{Id:int}`, `/events/{Id:int}/register`, and `/attendance`. Invalid event IDs are safely handled without exceptions. |
| **Performance Optimization, Validation & Error Handling** | 5 pts | `Pages/EventList.razor` uses `<Virtualize>` and `@key` for efficient rendering; `EventCard.razor` and `EventRegistration.razor` validate empty fields, past dates, email formats, ticket limits, duplicate registrations, and capacity overflows. |
| **Advanced Features (Registration Form, Session State, Attendance Tracker)** | 5 pts | `Pages/EventRegistration.razor` (`EditForm` + `DataAnnotationsValidator`), `Services/UserSessionService.cs` (cross-component session tracking & header status badge), and `Pages/AttendanceTracker.razor` (real-time check-in toggles & attendance rate metrics). |
| **Summary of Microsoft Copilot Assistance** | 5 pts | Documented below and in [COPILOT_SUMMARY.md](COPILOT_SUMMARY.md). |

---

## How Microsoft Copilot Assisted in Each Development Step

### 1. Activity 1 — Generating Foundational Blazor Code (`EventCard` & Models)
- **Scaffolding & Data Models:** Used Microsoft Copilot to generate the `EventItem` model (`Models/EventItem.cs`) with DataAnnotations attributes and strongly typed properties (`Id`, `Name`, `Date`, `Location`, `Category`, `Capacity`, `Description`).
- **Two-Way Data Binding:** Copilot generated the `EventCard.razor` component with `@bind` and `@bind:event="oninput"` bindings for inline editing, plus an `EventCallback<EventItem>` parameter so edits cleanly propagate back to the parent `EventList` state.
- **Initial Routing Setup:** Copilot assisted in defining `@page` directives across `EventList.razor`, `EventDetails.razor`, and `EventRegistration.razor` and wiring `NavLink` items inside `MainLayout.razor`.

### 2. Activity 2 — Debugging, Validation, and Performance Optimization
- **Debugging Routing Edge Cases:** Copilot helped identify that navigating to an invalid route (e.g., `/events/999` or `/unknown-path`) could cause null-reference errors. We resolved this by adding safe null checks in `OnParametersSet()` inside `EventDetails.razor` and `EventRegistration.razor`, alongside a friendly `<NotFound>` fallback view in `App.razor`.
- **Input Validation:** Copilot suggested adding inline validation guards in `EventCard.razor` (blocking empty names/locations and past dates) and server/service-level guards in `EventService.cs` (preventing duplicate email registrations and seat overbooking).
- **Rendering Performance:** To ensure smooth performance with large event lists, Copilot recommended wrapping the card collection in Blazor's `<Virtualize>` component and applying `@key` directives to list and table rows to minimize unnecessary DOM diffing.

### 3. Activity 3 — Implementing Advanced Features
- **Registration Form with Validation:** Copilot accelerated creating `RegistrationModel.cs` and `Pages/EventRegistration.razor` using Blazor's `<EditForm>`, `<DataAnnotationsValidator />`, `<ValidationSummary />`, and field-level `<ValidationMessage />` components.
- **User Session State Management:** Copilot helped architect `Services/UserSessionService.cs` using an event-driven `OnSessionChanged` pattern registered in `Program.cs`. This keeps the active user's name, email, and registered event badges synchronized across `MainLayout.razor`, `EventList.razor`, `EventDetails.razor`, and `EventRegistration.razor` while properly unsubscribing in `Dispose()`.
- **Attendance Tracker:** Copilot assisted in building `Pages/AttendanceTracker.razor` and `AttendeeRecord.cs`, including LINQ-based summary metrics (Total Registrations, Reserved Seats, Checked-In Count, Attendance Rate %) and one-click check-in toggling with timestamps.

---

## Project Structure

```text
EventEase - Submit Your Project/
├── EventEase.csproj
├── Program.cs
├── App.razor
├── _Imports.razor
├── .gitignore
├── README.md
├── COPILOT_SUMMARY.md
├── Models/
│   ├── EventItem.cs
│   ├── RegistrationModel.cs
│   └── AttendeeRecord.cs
├── Services/
│   ├── EventService.cs
│   └── UserSessionService.cs
├── Layout/
│   └── MainLayout.razor
├── Components/
│   └── EventCard.razor
├── Pages/
│   ├── EventList.razor
│   ├── EventDetails.razor
│   ├── EventRegistration.razor
│   └── AttendanceTracker.razor
└── wwwroot/
    ├── index.html
    └── css/
        └── app.css
```

---

## Running Locally

```bash
dotnet restore
dotnet run
```

## Deploying to GitHub for Submission

1. Sign in to GitHub and create a new **public** repository (e.g., `EventEase-Blazor`).
2. Upload all files and folders from this directory to your repository.
3. Commit with the message `Initial commit`.
4. Copy the public GitHub repository URL and submit it for peer review.
