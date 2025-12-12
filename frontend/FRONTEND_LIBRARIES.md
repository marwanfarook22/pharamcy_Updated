# Frontend Libraries Used in Pharmacy Inventory Project

This document lists all the libraries and dependencies used in the frontend of the Pharmacy Inventory project.

## Production Dependencies

### Core Framework
- **react** (^18.2.0) - JavaScript library for building user interfaces
- **react-dom** (^18.2.0) - React package for working with the DOM

### Routing
- **react-router-dom** (^6.20.0) - Declarative routing for React applications

### HTTP Client
- **axios** (^1.6.2) - Promise-based HTTP client for making API requests

### State Management & Data Fetching
- **react-query** (^3.39.3) - Powerful data synchronization library for React

### Forms
- **react-hook-form** (^7.48.2) - Performant, flexible and extensible forms with easy-to-use validation

### UI Components & Icons
- **@fortawesome/fontawesome-svg-core** (^7.1.0) - Font Awesome SVG core library
- **@fortawesome/free-solid-svg-icons** (^7.1.0) - Font Awesome solid icons
- **@fortawesome/react-fontawesome** (^3.1.0) - Font Awesome React component
- **lucide-react** (^0.294.0) - Beautiful & consistent icon toolkit made by the community

### Carousel
- **embla-carousel-react** (^8.6.0) - React wrapper for Embla Carousel
- **embla-carousel-auto-height** (^8.6.0) - Auto height plugin for Embla Carousel
- **embla-carousel-autoplay** (^8.6.0) - Autoplay plugin for Embla Carousel

### Notifications
- **react-toastify** (^9.1.3) - React notifications made easy

### Charts & Data Visualization
- **recharts** (^3.4.1) - Redefined chart library built with React and D3

### Date Utilities
- **date-fns** (^2.30.0) - Modern JavaScript date utility library

### Email Services
- **@emailjs/browser** (^4.4.1) - EmailJS SDK for sending emails from the browser

## Development Dependencies

### Build Tools
- **vite** (^7.2.4) - Next generation frontend tooling
- **@vitejs/plugin-react** (^4.2.1) - Official Vite plugin for React

### Styling
- **tailwindcss** (^3.3.6) - A utility-first CSS framework
- **postcss** (^8.4.32) - Tool for transforming CSS with JavaScript
- **autoprefixer** (^10.4.16) - PostCSS plugin to parse CSS and add vendor prefixes

### TypeScript Types
- **@types/react** (^18.2.43) - TypeScript type definitions for React
- **@types/react-dom** (^18.2.17) - TypeScript type definitions for react-dom

### Linting
- **eslint** (^8.55.0) - Pluggable JavaScript linter
- **eslint-plugin-react** (^7.33.2) - React specific linting rules for ESLint
- **eslint-plugin-react-hooks** (^4.6.0) - ESLint rules for React Hooks
- **eslint-plugin-react-refresh** (^0.4.5) - ESLint plugin for React Refresh

## Summary

- **Total Production Dependencies:** 17
- **Total Development Dependencies:** 10
- **Total Libraries:** 27

## Installation

To install all dependencies, run:
```bash
npm install
```

## Notes

- All version numbers use the caret (^) prefix, which allows compatible version updates
- This project uses Vite as the build tool instead of Create React App
- Tailwind CSS is used for styling instead of traditional CSS frameworks
- React Query is used for server state management and data fetching

