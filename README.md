# FileRecall

FileRecall is a local-first file indexing and organization tool built with .NET and Blazor.

The goal is to turn a secondary laptop or home machine into a personal file server with smart file search, duplicate detection, reviewable suggestions, and later AI-assisted summaries and organization.

## Current features

- Scan a configured inbox folder
- Store file metadata in SQLite
- View indexed files in a Blazor dashboard
- Search and filter files
- Categorize files by extension
- View detailed file metadata
- Track scan history
- Calculate SHA-256 file hashes
- Detect duplicate files by content hash
- Review duplicate suggestions
- Mark suggestions as reviewed, ignored, or outdated
- Clean up resolved suggestion records
- Dashboard with file totals, scan status, categories, and suggestion counts

## Tech stack

- .NET
- Blazor
- Entity Framework Core
- SQLite
- C#

## Local setup

Clone the repository:

```powershell
git clone https://github.com/YOUR_USERNAME/FileRecall.git
cd FileRecall
````

Create your local development config:

```powershell
copy FileRecall.Web\appsettings.Development.example.json FileRecall.Web\appsettings.Development.json
```

Update the paths in:

```text
FileRecall.Web\appsettings.Development.json
```

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=C:\\Dev\\FileRecall\\data\\filerecall-dev.db"
  },
  "FileRecall": {
    "RootPath": "Z:\\",
    "InboxPath": "Z:\\Inbox"
  }
}
```

Create the database:

```powershell
dotnet ef database update --project .\FileRecall.Infrastructure --startup-project .\FileRecall.Web
```

Run the app:

```powershell
dotnet run --project .\FileRecall.Web
```

## Roadmap

### v2: Text extraction

* Extract text from TXT files
* Extract text from PDF files
* Extract text from DOCX files
* Store extracted content safely
* Search inside file contents

### v3: AI features

* AI file summaries
* AI tag suggestions
* AI rename suggestions
* AI folder suggestions
* Manual approval workflow for AI actions

### v4: Server mode

* Run FileRecall directly on a secondary laptop
* Access dashboard from another device
* Add authentication
* Add safe remote access through VPN/Tailscale

## Safety

FileRecall does not currently delete, move, or rename real files. Suggestions are review-only and stored in the database.
