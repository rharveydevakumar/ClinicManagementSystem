# Quick Start Guide - Clinic Management System

## 🚀 Start Both Backend & Frontend in Parallel

### Terminal 1: Start Backend (.NET API)
```bash
cd /Users/harveydevakumar/projects/ClinicManagementSystem
dotnet run --project src/ClinicManagementSystem.API
```
Backend available at: `http://localhost:5025`

### Terminal 2: Start Frontend (React)
```bash
cd /Users/harveydevakumar/projects/ClinicManagementSystem-UI
npm run dev
```
Frontend available at: `http://localhost:5173`

---

## 🧪 Test the Application

### 1. Open React App
Open browser and go to: `http://localhost:5173`

### 2. Login
- Navigate to Login page
- Use credentials (you'll need to create a user first via API or admin panel)

### 3. Test Features
- **Appointments**: Create and manage appointments
- **Consultations**: Create consultation records
- **Prescriptions**: Create and search medications
- **Billing**: Manage invoices and payments
- **Attendance**: Mark staff attendance

### 4. Monitor API Requests
- Open browser Developer Tools (F12)
- Go to Network tab
- Watch API calls to backend
- Check JWT tokens in Cookies tab

---

## �� Pre-requisites Checklist

- [ ] .NET 8 SDK installed: `dotnet --version`
- [ ] PostgreSQL running on localhost:5432
- [ ] Node.js 18+ installed: `node --version`
- [ ] Database `clinicms` created
- [ ] Backend builds successfully: `dotnet build`
- [ ] Frontend dependencies installed: `npm install`

---

## 🔧 Troubleshooting Quick Fixes

### Port 5025 already in use
```bash
lsof -ti:5025 | xargs kill -9
```

### Port 5173 already in use
```bash
lsof -ti:5173 | xargs kill -9
```

### Database connection error
```bash
# Check PostgreSQL
psql -U harveydevakumar -d clinicms

# Run migrations
cd src/ClinicManagementSystem.API
dotnet ef database update
```

### Frontend can't reach backend
- Verify `.env.local` has: `VITE_API_URL=http://localhost:5025/api`
- Restart frontend: `npm run dev`
- Check Network tab in browser DevTools

---

## 📚 Useful Links

- Backend Swagger UI: `http://localhost:5025/swagger`
- React Frontend: `http://localhost:5173`
- Full Integration Guide: `./UI-BACKEND-INTEGRATION.md`

---

## 🎯 What's Implemented

✅ Backend API (10 Controllers, 50+ CQRS Handlers)
✅ React Frontend (Pre-configured API Client)
✅ Authentication (JWT with Refresh Token)
✅ CORS Configuration
✅ Error Handling & Logging
✅ Multi-tenant Support (Ready)

🔄 Pending:
- Database Migrations & Seeding
- Advanced Component Implementation
- Integration Testing
- Performance Optimization

---

## 📞 Need Help?

Check the main integration guide:
```bash
cat UI-BACKEND-INTEGRATION.md
```
