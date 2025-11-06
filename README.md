# BlazorDesktopApp

This Blazor Desktop Application provides a streamlined interface to manage project publishing tasks. The UI centers around **control buttons**, each connected to backend APIs or service functions that handle file export, scheduled publishing, and saving schedules.

---

## 🔘 1. **Publish Now**

**Purpose:**
Generates a new `.xer` file based on the current project data.

**Process Flow:**

1. Sends a POST request to:

   ```http
   POST api/ExportDownload/publish
   ```
2. The backend creates a new `.xer` file in the export directory.
3. That file is then copied into a destination folder in Autodesk Docs.
4. It is then deleted from the source folder after the transfer to the destination folder.

**Outcome:**
A new `.xer` file is generated and stored in Autodesk Docs.

---

## 🔘 2. **Run Scheduled Publish**

**Purpose:**
Runs the automated publish process — beginning with creating a fresh `.xer` file and then triggering the backend schedule.

**Process Flow:**

1. The app first executes the **Publish Now** process to ensure the latest `.xer` file exists:

   ```csharp
   await Http.PostAsJsonAsync("api/ExportDownload/publish", payload);
   ```
2. Then, it triggers:

   ```http
   POST api/Schedule/runSchedule
   ```
3. The backend then checks the database for any schedules that is between the current time and 30 minutes ago.
4. If a schedule is detected, it then does the same process as the Publish now, which copies it into Autodesk then deletes from source folder.

**Outcome:**
The user receives an email about the schedule.

---



