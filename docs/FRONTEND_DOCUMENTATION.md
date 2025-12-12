# Frontend Documentation

Complete documentation for the React frontend application.

## Overview

The frontend is a single-page application (SPA) built with React 18.2 and Vite 7.2. It provides a modern, responsive user interface for the Pharmacy Inventory Management System.

## Technology Stack

- **Framework**: React 18.2
- **Build Tool**: Vite 7.2
- **Routing**: React Router DOM 6.20
- **State Management**: React Context API
- **HTTP Client**: Axios 1.6.2
- **Styling**: Tailwind CSS 3.3.6
- **Forms**: React Hook Form 7.48.2
- **Icons**: FontAwesome 7.1.0
- **Notifications**: React Toastify 9.1.3
- **Charts**: Recharts 3.4.1
- **Date Utilities**: date-fns 2.30.0
- **Email**: EmailJS 4.4.1

## Project Structure

```
frontend/
├── public/                    # Static assets
│   └── images/               # Image files
├── src/
│   ├── components/           # React Components
│   │   ├── admin/            # Admin dashboard components
│   │   ├── auth/             # Authentication components
│   │   ├── bills/            # Bill management
│   │   ├── brands/           # Brand pages
│   │   ├── cart/             # Shopping cart
│   │   ├── categories/       # Category pages
│   │   ├── chatbot/          # Chatbot component
│   │   ├── checkout/         # Checkout process
│   │   ├── help/             # Help center
│   │   ├── layout/           # Layout components
│   │   ├── medicines/        # Medicine listing
│   │   ├── messages/         # Messaging system
│   │   ├── offers/           # Special offers
│   │   ├── products/         # Product details
│   │   ├── profile/          # User profile
│   │   ├── refunds/          # Refund requests
│   │   ├── sale/             # Sale page
│   │   ├── support/          # Support page
│   │   └── team/             # Team page
│   ├── context/              # React Context Providers
│   │   ├── AuthContext.jsx   # Authentication state
│   │   └── ChatbotContext.jsx # Chatbot state
│   ├── services/             # API Service Layer
│   │   └── api.js            # Axios configuration and API methods
│   ├── utils/                # Utility Functions
│   │   ├── ProtectedRoute.jsx # Route protection
│   │   ├── dateUtils.js      # Date formatting
│   │   ├── emailService.js   # Email service
│   │   └── medicineImages.js # Medicine image utilities
│   ├── App.jsx               # Main App component
│   ├── main.jsx              # Application entry point
│   └── index.css              # Global styles
├── package.json              # Dependencies
├── vite.config.js            # Vite configuration
├── tailwind.config.js        # Tailwind CSS configuration
└── postcss.config.js         # PostCSS configuration
```

## Component Organization

### Layout Components (`components/layout/`)

- **Navbar.jsx** - Main navigation bar with user menu
- **Footer.jsx** - Footer component
- **BannerSlider.jsx** - Banner carousel slider
- **AnnouncementBanner.jsx** - Announcement banner

### Authentication Components (`components/auth/`)

- **Login.jsx** - User login form
- **Register.jsx** - User registration form

### Admin Components (`components/admin/`)

- **AdminDashboard.jsx** - Main admin dashboard
- **MedicineManagement.jsx** - Medicine CRUD operations
- **CategoryManagement.jsx** - Category management
- **BrandManagement.jsx** - Brand management
- **SupplierManagement.jsx** - Supplier management
- **OrderManagement.jsx** - Order management
- **UserManagement.jsx** - User management
- **CouponManagement.jsx** - Coupon management
- **ExpiryAlertsManagement.jsx** - Expiry alerts management
- **RefundRequestsManagement.jsx** - Refund requests management
- **SupplierReturnRequestsManagement.jsx** - Supplier returns management
- **BannerManagement.jsx** - Banner image management
- **MessageManagement.jsx** - Message management
- **BestSellingProducts.jsx** - Sales analytics
- **OutOfStockNotifications.jsx** - Stock alerts
- **NotificationBell.jsx** - Notification component

### Feature Components

- **Cart** (`components/cart/`) - Shopping cart functionality
- **Checkout** (`components/checkout/`) - Checkout process
- **Medicines** (`components/medicines/`) - Medicine listing
- **Products** (`components/products/`) - Product details
- **Categories** (`components/categories/`) - Category pages
- **Brands** (`components/brands/`) - Brand pages
- **Messages** (`components/messages/`) - User messages
- **Refunds** (`components/refunds/`) - Refund requests
- **Profile** (`components/profile/`) - User profile

## Routing

Routes are defined in `App.jsx`:

```jsx
<Routes>
  <Route path="/login" element={<Login />} />
  <Route path="/register" element={<Register />} />
  <Route path="/" element={<MedicineList />} />
  <Route path="/medicines" element={<MedicineList />} />
  <Route path="/products/:id" element={<ProductDetail />} />
  <Route
    path="/cart"
    element={
      <ProtectedRoute>
        <Cart />
      </ProtectedRoute>
    }
  />
  <Route
    path="/checkout"
    element={
      <ProtectedRoute>
        <Checkout />
      </ProtectedRoute>
    }
  />
  <Route
    path="/admin"
    element={
      <ProtectedRoute roles={["Admin", "Pharmacist"]}>
        <AdminDashboard />
      </ProtectedRoute>
    }
  />
  {/* More routes... */}
</Routes>
```

### Protected Routes

The `ProtectedRoute` component ensures users are authenticated and have required roles:

```jsx
<ProtectedRoute roles={["Admin", "Pharmacist"]}>
  <AdminDashboard />
</ProtectedRoute>
```

## State Management

### Context API

#### AuthContext

Manages authentication state:

```jsx
const { user, token, login, logout, isAuthenticated } = useAuth();
```

**State:**

- `user` - Current user object
- `token` - JWT token
- `isAuthenticated` - Boolean authentication status

**Methods:**

- `login(email, password)` - Login user
- `logout()` - Logout user
- `register(userData)` - Register new user

#### ChatbotContext

Manages chatbot state and interactions.

### Local State

Components use React hooks for local state:

```jsx
const [medicines, setMedicines] = useState([]);
const [loading, setLoading] = useState(false);
```

## API Integration

### Axios Configuration

The API service is configured in `services/api.js`:

```javascript
import axios from "axios";

const API_BASE_URL = import.meta.env.VITE_API_URL || "/api";

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    "Content-Type": "application/json",
  },
});

// Request interceptor - adds JWT token
api.interceptors.request.use((config) => {
  const token = localStorage.getItem("token");
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Response interceptor - handles errors
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem("token");
      localStorage.removeItem("user");
      window.location.href = "/login";
    }
    return Promise.reject(error);
  }
);
```

### API Methods

API methods are organized by feature:

```javascript
// Authentication
export const authAPI = {
  login: (credentials) => api.post("/auth/login", credentials),
  register: (userData) => api.post("/auth/register", userData),
};

// Medicines
export const medicinesAPI = {
  getAll: (params) => api.get("/medicines", { params }),
  getById: (id) => api.get(`/medicines/${id}`),
  create: (data) => api.post("/medicines", data),
  update: (id, data) => api.put(`/medicines/${id}`, data),
  delete: (id) => api.delete(`/medicines/${id}`),
};

// More API methods...
```

## Styling

### Tailwind CSS

The project uses Tailwind CSS for styling. Configuration is in `tailwind.config.js`:

```javascript
module.exports = {
  content: ["./index.html", "./src/**/*.{js,ts,jsx,tsx}"],
  theme: {
    extend: {
      colors: {
        primary: "#your-primary-color",
        // Custom colors
      },
    },
  },
  plugins: [],
};
```

### Component Styling

Components use Tailwind utility classes:

```jsx
<div className="bg-white rounded-lg shadow-md p-6">
  <h2 className="text-2xl font-bold text-gray-800">Title</h2>
</div>
```

## Forms

### React Hook Form

Forms use React Hook Form for validation and state management:

```jsx
import { useForm } from "react-hook-form";

const LoginForm = () => {
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm();

  const onSubmit = async (data) => {
    await authAPI.login(data);
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)}>
      <input {...register("email", { required: true })} />
      {errors.email && <span>Email is required</span>}
      <button type="submit">Login</button>
    </form>
  );
};
```

## Environment Variables

Create a `.env` file in the frontend directory:

```env
VITE_API_URL=http://localhost:5000/api
```

Access in code:

```javascript
const apiUrl = import.meta.env.VITE_API_URL;
```

## Development

### Running Development Server

```bash
npm run dev
```

Starts development server on `http://localhost:3000` (configurable in `vite.config.js`).

### Building for Production

```bash
npm run build
```

Creates optimized production build in `dist/` directory.

### Preview Production Build

```bash
npm run preview
```

Serves the production build locally for testing.

## Key Features

### 1. Responsive Design

All components are responsive and work on mobile, tablet, and desktop devices.

### 2. Real-time Updates

- Cart updates in real-time
- Stock availability checks
- Order status updates

### 3. Error Handling

Global error handling via Axios interceptors:

```javascript
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      // Redirect to login
    }
    // Show error toast
    toast.error(error.response?.data?.message || "An error occurred");
    return Promise.reject(error);
  }
);
```

### 4. Loading States

Components show loading indicators during API calls:

```jsx
const [loading, setLoading] = useState(false);

useEffect(() => {
  setLoading(true);
  fetchData().finally(() => setLoading(false));
}, []);

if (loading) return <LoadingSpinner />;
```

### 5. Toast Notifications

React Toastify for user notifications:

```jsx
import { toast } from "react-toastify";

toast.success("Operation successful!");
toast.error("An error occurred");
toast.info("Information message");
```

## Component Patterns

### 1. Container/Presentational Pattern

Separate data fetching from presentation:

```jsx
// Container component
const MedicineListContainer = () => {
  const [medicines, setMedicines] = useState([]);

  useEffect(() => {
    fetchMedicines().then(setMedicines);
  }, []);

  return <MedicineList medicines={medicines} />;
};

// Presentational component
const MedicineList = ({ medicines }) => {
  return (
    <div>
      {medicines.map((medicine) => (
        <MedicineCard key={medicine.id} medicine={medicine} />
      ))}
    </div>
  );
};
```

### 2. Custom Hooks

Reusable logic in custom hooks:

```jsx
const useMedicines = () => {
  const [medicines, setMedicines] = useState([]);
  const [loading, setLoading] = useState(false);

  const fetchMedicines = async () => {
    setLoading(true);
    try {
      const response = await medicinesAPI.getAll();
      setMedicines(response.data);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchMedicines();
  }, []);

  return { medicines, loading, refetch: fetchMedicines };
};
```

## Performance Optimization

### 1. Code Splitting

Vite automatically code-splits based on routes.

### 2. Lazy Loading

Lazy load components:

```jsx
import { lazy, Suspense } from "react";

const AdminDashboard = lazy(() => import("./components/admin/AdminDashboard"));

<Suspense fallback={<Loading />}>
  <AdminDashboard />
</Suspense>;
```

### 3. Memoization

Use `useMemo` and `useCallback` for expensive operations:

```jsx
const filteredMedicines = useMemo(() => {
  return medicines.filter((m) => m.categoryId === selectedCategory);
}, [medicines, selectedCategory]);
```

## Testing

### Running Tests

```bash
npm test
```

### Linting

```bash
npm run lint
```

## Browser Support

- Chrome (latest)
- Firefox (latest)
- Safari (latest)
- Edge (latest)

## Common Patterns

### Fetching Data

```jsx
useEffect(() => {
  const fetchData = async () => {
    try {
      setLoading(true);
      const response = await api.get("/endpoint");
      setData(response.data);
    } catch (error) {
      toast.error("Failed to fetch data");
    } finally {
      setLoading(false);
    }
  };

  fetchData();
}, []);
```

### Form Submission

```jsx
const handleSubmit = async (data) => {
  try {
    setSubmitting(true);
    await api.post("/endpoint", data);
    toast.success("Success!");
    navigate("/success");
  } catch (error) {
    toast.error(error.response?.data?.message || "Error");
  } finally {
    setSubmitting(false);
  }
};
```

## Troubleshooting

### CORS Issues

Ensure backend CORS is configured to allow frontend origin.

### API Connection Issues

Check:

1. Backend is running
2. API URL is correct in `.env`
3. Proxy configuration in `vite.config.js`

### Build Issues

Clear cache and rebuild:

```bash
rm -rf node_modules dist
npm install
npm run build
```

---

For more information:

- [API Documentation](API_DOCUMENTATION.md)
- [Getting Started Guide](GETTING_STARTED.md)
- [React Documentation](https://react.dev/)
