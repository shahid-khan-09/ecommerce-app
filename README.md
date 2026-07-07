# E-Commerce Web Application

A full-stack e-commerce project built with ASP.NET Core MVC, C#, and Entity Framework Core.

# Tech Stack

- "Framework":- ASP.NET Core MVC (.NET 10)
- Language:- C#
- Database:- SQL Server + Entity Framework Core
- ORM Patter-: Repository Pattern + Unit of Work
- Frontend:- HTML5, CSS3, JavaScript, Bootstrap
- Authentication:-  ASP.NET Core Identity, Google OAuth, Facebook OAuth
- Payment:- Stripe.net
- SMS:- Twilio
- Email:- SMTP Gmail
- QR Code:- QRCoder Library

# Features

## Customer
- Product browsing with categories and cover types
- Shopping cart management
- Order placement and tracking
- Stripe payment integration
- QR code cart sharing
- Email & SMS order confirmation
- Google and Facebook social login

## Admin
- Product management (CRUD)
- Category and Cover Type management
- Company management
- User management with role assignment
- Order management and status updates

## 🏗️ Architecture
- **3-Tier Architecture** — Presentation, Business Logic, Data Access
- **Repository Pattern** with Unit of Work
- **Areas** — Admin and Customer separated

## 🛠️ How to Run Locally
1. Clone the repository
2. Update connection string in `appsettings.json`
3. Add secret keys via User Secrets
4. Run `Update-Database` in Package Manager Console
5. Press F5 to run

## 👨‍💻 Developer
**Shahid Mohammad** — Full Stack Developer Trainee  
📧 shahidkhan008055@gmail.com
