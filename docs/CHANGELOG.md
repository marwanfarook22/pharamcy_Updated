# Changelog

All notable changes to the Pharmacy Inventory Management System will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Planned Features

- Token refresh mechanism
- Email notifications
- Advanced analytics dashboard
- Mobile app support
- Multi-language support

---

## [1.0.0] - 2024-01-01

### Added

#### Core Features

- User authentication and authorization (JWT)
- Role-based access control (Admin, Pharmacist, Customer)
- Medicine and batch management
- FEFO (First Expiry First Out) order processing
- Automated expiry alerts (30 days and expired)
- Shopping cart functionality
- Order processing with FEFO batch selection
- Payment processing
- Automatic bill/invoice generation

#### Inventory Management

- Medicine CRUD operations
- Batch management with expiry tracking
- Category management
- Brand management
- Supplier management
- Stock tracking at batch level
- Low stock and out of stock notifications

#### E-Commerce Features

- Product catalog with search and filtering
- Shopping cart with stock validation
- Checkout process
- Coupon system (Percentage, Fixed Amount, Free Shipping)
- Order history
- Product reviews/comments

#### Admin Features

- Admin dashboard
- User management
- Order management
- Coupon management
- Expiry alerts management
- Banner image management
- Messaging system (admin to users)
- Refund request management
- Supplier return request management
- Sales analytics

#### Customer Features

- Browse and search medicines
- Add to cart
- Place orders
- View order history
- Request refunds
- View messages from admin
- Product reviews

#### Technical Features

- RESTful API with 18 controllers
- Swagger/OpenAPI documentation
- Entity Framework Core with MySQL
- React frontend with Vite
- Tailwind CSS styling
- Responsive design
- JWT authentication
- BCrypt password hashing
- CORS configuration
- Database seeding

### Security

- JWT token-based authentication
- BCrypt password hashing
- Role-based authorization
- Input validation
- SQL injection protection (EF Core)

### Documentation

- Complete API documentation
- Getting started guide
- Architecture documentation
- Frontend documentation
- Database schema documentation
- Features documentation
- Authentication guide
- Deployment guide
- Contributing guidelines
- Troubleshooting guide

---

## Version History

### Version 1.0.0 (Initial Release)

- Complete pharmacy inventory management system
- Full e-commerce functionality
- Admin, Pharmacist, and Customer roles
- FEFO order processing
- Automated expiry tracking
- Comprehensive documentation

---

## Migration Notes

### From Development to Production

1. **Update Configuration**

   - Change JWT secret key
   - Update database connection string
   - Configure CORS for production domain
   - Set environment variables

2. **Database Migration**

   ```bash
   dotnet ef database update --connection "PRODUCTION_CONNECTION_STRING"
   ```

3. **Build and Deploy**

   - Build backend: `dotnet publish -c Release`
   - Build frontend: `npm run build`
   - Deploy to production server

4. **Security Checklist**
   - [ ] HTTPS enabled
   - [ ] Strong secret keys
   - [ ] Database passwords changed
   - [ ] CORS configured
   - [ ] Environment variables set
   - [ ] Logging configured

---

## Breaking Changes

### Version 1.0.0

- Initial release - no breaking changes

---

## Deprecations

None currently.

---

## Known Issues

### Version 1.0.0

- Token refresh not implemented (users must re-login when token expires)
- No rate limiting on API endpoints
- No email notifications
- No password reset functionality

---

## Future Roadmap

### Version 1.1.0 (Planned)

- Token refresh mechanism
- Password reset functionality
- Email notifications
- Enhanced analytics

### Version 1.2.0 (Planned)

- Mobile app support
- Push notifications
- Advanced reporting
- Multi-language support

### Version 2.0.0 (Future)

- Microservices architecture
- Real-time updates (WebSockets)
- Advanced inventory forecasting
- Integration with external systems

---

## Contributors

Thank you to all contributors who have helped improve this project!

---

## Links

- [API Documentation](API_DOCUMENTATION.md)
- [Getting Started Guide](GETTING_STARTED.md)
- [Architecture Guide](ARCHITECTURE.md)
- [Features Documentation](FEATURES.md)

---

**Note**: This changelog will be updated as new versions are released.
