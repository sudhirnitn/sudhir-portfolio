# PortfolioWebApp (.NET 10 ASP.NET Core MVC)

Modern, responsive personal developer portfolio web application built with **ASP.NET Core MVC (.NET 10)**.

## Features
- **Dark / Light Mode Toggle** with `localStorage` persistence and system preference detection
- **Single-File Content Editing**: Update everything inside `Data/portfolio.json` (changes reload automatically on refresh — no restart needed)
- **Project Filtering & Case Study Pages**: Filter projects by category (`Web App`, `API`, `Tool`) and open dedicated detail pages (`/Home/Project/{id}`)
- **Interactive Animations**: Rotating role typewriter, scroll reveals, animated stat counters, and skill proficiency bars
- **Working Contact Form**: Server-side DataAnnotations validation, anti-forgery protection, AJAX feedback, toast notifications, and persistence to `Data/messages.json`

## Quick Start
```powershell
cd d:\AntiGravityProject\PortfolioWebApp
dotnet run
```
Then open the printed URL (for example `http://localhost:5267`).

## How to Customize
1. Open [Data/portfolio.json](Data/portfolio.json)
2. Replace `fullName`, `brandText`, `monogram`, `shortBio`, `email`, `socialLinks`, `skills`, `projects`, `experience`, and `education` with your own details
3. Save the file and refresh your browser — updates appear immediately!
4. Contact form submissions are stored in `Data/messages.json`.
