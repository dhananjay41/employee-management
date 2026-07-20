# Employee Management System - Frontend

A modern, responsive Single Page Application (SPA) built with **React** and **Vite** for managing employees, departments, and roles.

## Features

- **Modern Stack**: Lightning-fast builds with Vite and React 18.
- **State Management**: Zustand for clean, lightweight global state (e.g., authentication).
- **Routing**: React Router for seamless client-side navigation.
- **Dynamic Dashboard**: Beautiful UI with data visualizations and quick stats.
- **Secure Integration**: Intercepts HTTP requests to automatically inject JWT authentication headers via Axios.

## Prerequisites

- [Node.js](https://nodejs.org/) (v18 or higher recommended)
- npm or yarn

## Environment Variables (.env)

Create a `.env` file in the root of the `frontend` directory:

```env
# The base URL pointing to the Backend API
VITE_API_BASE_URL=http://localhost:5000/api/v1
```

## Local Setup Instructions

1. **Install Dependencies**
   Navigate to the frontend directory and install the required npm packages:
   ```bash
   cd frontend
   npm install
   ```

2. **Start the Development Server**
   Run the local development server:
   ```bash
   npm run dev
   ```

3. **Access the Application**
   Open your browser and navigate to the URL provided in the terminal (usually `http://localhost:5173`).

## Available Scripts

In the project directory, you can run:

- `npm run dev`: Runs the app in development mode with Hot Module Replacement (HMR).
- `npm run build`: Builds the app for production to the `dist` folder.
- `npm run preview`: Bootstraps a local web server to preview your production build.

## Recommended IDE Setup

- [VS Code](https://code.visualstudio.com/) with the following extensions:
  - ESLint
  - Prettier
