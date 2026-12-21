# 🚀 FreshDesk Support System - Quick Start Guide

## Project Overview

This is a comprehensive **microservices-based help desk application** with:
- 🔐 **8 Backend Microservices** (C# .NET 10)
- 🎨 **Modern Angular 21 Frontend** (TypeScript, Standalone Components)
- 💾 **SQL Server Database** (auto-created with sample data)
- 🏗️ **API Gateway** for service routing

---

## ✅ Prerequisites

### Required Software:
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 20+](https://nodejs.org/) with npm
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or Developer)
- [Git](https://git-scm.com/)

### Recommended:
- Visual Studio 2026 Community
- VS Code with Angular extensions
- SQL Server Management Studio

---

## 📦 Project Structure

```
FreshDeskMicroservices/
├── freshdesk-ui/              # 🎨 Angular Frontend
├── Gateway/                   # 🌐 API Gateway (port 7196)
├── Auth.Api/                  # 🔐 Authentication (port 7141)
├── Tickets.Api/               # 🎫 Support Tickets (port 7102)
├── Contacts.Api/              # 👥 Contact Management (port 7111)
├── Knowledge.Api/             # 📚 Help Center (port 5087)
├── Notifications.Api/         # 📬 Email/SMS (port 7152)
├── Attachments.Api/           # 📎 File Management (port 7122)
└── Reports.Api/               # 📊 Analytics (port 7132)
```

---

## 🔧 Setup Instructions

### Step 1: Backend - SQL Server Configuration

Before running any backend service, **ensure SQL Server is running**.

For each microservice, verify the connection string in `appsettings.json`:

**Example (Knowledge.Api/appsettings.json):**
```json
{
  "ConnectionStrings": {
	"KnowledgeDb": "Server=.;Database=FreshDeskKnowledgeDb;Trusted_Connection=true;TrustServerCertificate=true"
  }
}
```

**Common Connection String Formats:**
- Local: `Server=.` or `Server=localhost`
- Named Instance: `Server=COMPUTERNAME\SQLEXPRESS`
- With Authentication: `Server=.;User Id=sa;Password=YourPassword`

### Step 2: Start Backend Services

**Open 8 Terminal Windows/Tabs** (one for each service):

```bash
# Terminal 1 - Gateway (must start first!)
cd Gateway
dotnet run

# Terminal 2 - Auth.Api
cd Auth.Api
dotnet run

# Terminal 3 - Tickets.Api
cd Tickets.Api
dotnet run

# Terminal 4 - Contacts.Api
cd Contacts.Api
dotnet run

# Terminal 5 - Knowledge.Api
cd Knowledge.Api
dotnet run

# Terminal 6 - Notifications.Api
cd Notifications.Api
dotnet run

# Terminal 7 - Attachments.Api
cd Attachments.Api
dotnet run

# Terminal 8 - Reports.Api
cd Reports.Api
dotnet run
```

### Step 3: Start Frontend

```bash
cd freshdesk-ui

# Install dependencies (if not already done)
npm install

# Start development server
npm run start

# Or on a specific port:
npm run watch
```

The app will be available at: **http://127.0.0.1:4200**

---

## 🔑 Demo Login Credentials

### Quick Fill Demo Buttons (in Login Form):

**Admin Account:**
- Email: `admin@freshdesk.com`
- Password: `Admin@123`
- Access: All features, user management

**Agent Account:**
- Email: `agent@freshdesk.com`
- Password: `Agent@123`
- Access: Ticket management, contacts, reports, help center

### Create New Account:

Click **"Sign up"** on home page to create a customer account.
- Role: Customer
- Access: Create tickets, view help, notifications

---

## 🎯 Application Features

### 👨‍💼 Admin Features:
- ✅ Manage all support tickets
- ✅ Create/edit/delete help articles
- ✅ View all notifications
- ✅ Manage users and roles
- ✅ Access reports and analytics
- ✅ Manage contacts

### 🧑‍💼 Agent Features:
- ✅ View all customer tickets (not just theirs)
- ✅ Change ticket status and priority
- ✅ Manage customer contacts
- ✅ Create/edit help articles
- ✅ View team reports
- ✅ Access notifications

### 👤 Customer Features:
- ✅ Create support tickets
- ✅ View all my tickets
- ✅ Reply to tickets
- ✅ Upload/download attachments
- ✅ Search help articles
- ✅ View my notifications

---

## 🌐 API Endpoints

All APIs are accessed through the **Gateway** at `http://localhost:7196`

### Frontend Proxy:
Frontend at `http://127.0.0.1:4200` proxies `/api/*` to the Gateway

| Service | Port | Endpoints |
|---------|------|-----------|
| Gateway | 7196 | `/api/*` routing |
| Auth | 7141 | `/login`, `/signup`, `/users` |
| Tickets | 7102 | `/tickets`, `/tickets/{id}/replies` |
| Contacts | 7111 | `/contacts` |
| Knowledge | 5087 | `/articles`, `/categories` |
| Notifications | 7152 | `/notifications` |
| Attachments | 7122 | `/attachments` |
| Reports | 7132 | `/reports` |

---

## 📊 Database Schema

Each microservice has its own database with auto-creation on first run:

```
FreshDeskAuthDb         → Users, Roles
FreshDeskTicketsDb      → Tickets, TicketReplies
FreshDeskContactsDb     → Contacts
FreshDeskKnowledgeDb    → Articles
FreshDeskNotificationsDb → Notifications
FreshDeskAttachmentsDb  → Attachments, Files
FreshDeskReportsDb      → Reports, Metrics
```

---

## 🎨 UI Enhancements

The frontend includes:
- ✨ **Smooth Animations**: Fade-in, slide, hover effects
- 🎨 **Modern Design**: Emerald/Teal color scheme
- 📱 **Responsive Layout**: Works on mobile, tablet, desktop
- ♿ **Accessibility**: WCAG compliant
- ⚡ **Performance**: Fast animations using CSS transitions
- 🎯 **User Feedback**: Loading states, error messages, success notifications

### Key Pages:
- 🏠 **Home**: Hero section with feature overview
- 🔐 **Login/Signup**: Form-based authentication
- 🎫 **My Tickets**: Create and manage tickets (customers)
- 🎫 **All Tickets**: Manage all tickets (staff)
- 💬 **Ticket Details**: Conversation thread with attachments
- 📚 **Help Center**: Searchable article database
- 👥 **Contacts**: Contact directory (staff)
- 📊 **Reports**: Team analytics and metrics
- 👤 **Admin Users**: User management
- 📬 **Notifications**: Email and SMS log

---

## ⚠️ Troubleshooting

### "Port already in use"
```bash
# Find and kill process on port
netstat -ano | findstr :7196
taskkill /PID <PID> /F

# Or use different port
ng serve --port 4201
```

### "Connection string not initialized" (C# Backend)
- ✅ Ensure SQL Server is running
- ✅ Check database name in connection string
- ✅ Verify Windows/SQL authentication matches

### "Cannot GET /api/..."
- ✅ Ensure Gateway is running first
- ✅ Check all backend services are running
- ✅ Verify proxy config in `proxy.conf.json`

### Angular Build Errors
```bash
# Clean build cache
rm -r dist
rm -r .angular
npm run build
```

### CORS Errors
- ✅ Gateway handles CORS headers
- ✅ All backend services run through Gateway
- ✅ Check Gateway startup logs

---

## 🧪 Testing the Application

### 1. Home Page Test:
- [ ] Load `http://127.0.0.1:4200`
- [ ] See hero section with buttons
- [ ] See 6 feature cards
- [ ] Click "Sign up" or "Login"

### 2. Login Test:
- [ ] Click Admin button to auto-fill
- [ ] Click Login
- [ ] Should redirect to agent tickets page

### 3. Create Ticket Test (Customer):
- [ ] Sign up as customer
- [ ] Go to "My Tickets"
- [ ] Click "+ New Ticket"
- [ ] Fill form and submit
- [ ] See success message
- [ ] Ticket appears in list

### 4. Reply to Ticket Test:
- [ ] Click on a ticket
- [ ] Type reply in form
- [ ] Submit
- [ ] See reply appears in conversation

### 5. File Upload Test:
- [ ] On ticket details page
- [ ] Upload a file (.png, .pdf, .txt, etc.)
- [ ] Download file
- [ ] File contents match original

### 6. Help Center Test:
- [ ] Go to "Help" section
- [ ] Search for articles
- [ ] Click category chips
- [ ] Click article to read full content

### 7. Notifications Test:
- [ ] Go to Notifications
- [ ] Should see emails and SMS
- [ ] Click ticket link to open it

---

## 📚 Development Tips

### Hot Reload:
Changes to files automatically reload in browser while `npm run start` is running.

### Debugging:
- Use browser DevTools (F12)
- Check Network tab for API calls
- Check Console for JavaScript errors
- Use `debugger;` statement in code

### Database Inspection:
```bash
# Use SQL Server Management Studio to view databases:
# 1. Connect to localhost (or .)
# 2. View databases like FreshDeskTicketsDb
# 3. Inspect tables and data
```

### API Testing:
```bash
# Test API endpoints with curl:
curl -X GET "http://localhost:7196/api/articles" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

---

## 🚀 Production Deployment

### Frontend (freshdesk-ui):
```bash
# Build for production
npm run build

# Output in dist/freshdesk-ui
# Deploy to static hosting (Firebase, Netlify, Azure Static Web Apps, etc.)
```

### Backend Services:
```bash
# Build for production
dotnet build -c Release

# Publish
dotnet publish -c Release

# Deploy containers or Windows services
# Configure environment-specific appsettings.json
```

### Configuration for Production:
- Update connection strings to production database
- Change JWT secret/issuer
- Enable HTTPS
- Configure CORS properly
- Set up monitoring/logging
- Configure backup strategies

---

## 📞 Support

### Common Issues & Solutions:

**Q: Services won't start**
- A: Ensure .NET 10 SDK is installed: `dotnet --version`

**Q: Database errors**
- A: Verify SQL Server is running and accessible

**Q: Frontend won't load**
- A: Ensure Gateway is running (check terminal for errors)

**Q: API calls returning 401**
- A: Check Auth.Api is running, verify token in localStorage

---

## 🎓 Learning Resources

- [Angular Documentation](https://angular.dev)
- [.NET Documentation](https://learn.microsoft.com/dotnet)
- [Entity Framework Core](https://learn.microsoft.com/ef/core)
- [TypeScript Handbook](https://www.typescriptlang.org/docs)

---

## ✨ Next Steps

1. ✅ Set up backend services
2. ✅ Start frontend development server
3. ✅ Create test account
4. ✅ Explore all features
5. ✅ Customize branding/colors
6. ✅ Deploy to production

**Happy coding! 🎉**
