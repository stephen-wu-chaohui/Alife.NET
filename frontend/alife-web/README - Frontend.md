# Alife Web Frontend

Vue 3 TypeScript SPA for the Alife church management platform. Built with Vite, Tailwind CSS, Pinia, and Vue Router.

## Backend Compatibility

- Backend is now .NET 10.
- API defaults to `http://localhost:5097` when run with launch profile `http`.
- Authentication still uses cookie-based JWT (`withCredentials: true` remains required and valid).
- OpenAPI document is at `/openapi/v1.json` in development.

## Project Structure

```
src/
├── main.ts              - Vue app initialization
├── router.ts            - Route definitions and auth guards
├── App.vue              - Root component
├── api/                 - API client functions (Axios)
├── assets/              - Static files
├── components/          - Reusable Vue components
│   ├── Navigation.vue
│   ├── GroupCard.vue
│   └── ...
├── stores/              - Pinia global state
│   ├── auth.ts          - Authentication state
│   ├── groups.ts        - Group data
│   └── ...
├── types/               - TypeScript interfaces
│   └── api.ts           - API types
└── views/               - Page-level components
    ├── LoginView.vue
    ├── GroupsView.vue
    ├── GroupDetailView.vue
    └── ...

index.html              - HTML entry point
vite.config.ts          - Vite configuration
tailwind.config.js      - Tailwind CSS configuration
tsconfig.json           - TypeScript configuration
```

## Getting Started

### Prerequisites

- Node.js 20+
- npm 10+

### Installation

```bash
cd frontend/alife-web
npm install
```

### Development Server

```bash
npm run dev
```

Frontend runs on `http://localhost:5173`

**Note:** Ensure the backend API is running on `http://localhost:5097` (or update env value accordingly).

### Build for Production

```bash
npm run build
```

Creates optimized build in `dist/` directory

### Preview Production Build

```bash
npm run preview
```

Serves the built assets locally for testing

## Technology Stack

### Core Stack

- **Vue 3** - Progressive JavaScript framework
- **TypeScript** - Type-safe JavaScript
- **Vite** - Fast build tool with HMR
- **Vue Router 4** - Client-side routing
- **Pinia** - Lightweight state management

### UI & Styling

- **Tailwind CSS 3** - Utility-first CSS framework
- **PostCSS** - CSS processing
- **AutoPrefixer** - CSS vendor prefixes

### HTTP Client

- **Axios** - Promise-based HTTP client
  - Auto-configured for cookie-based auth
  - All requests include `withCredentials: true`

## Configuration

### Environment Variables

Create `.env` (or `.env.local` for local overrides):

```env
VITE_API_BASE_URL=http://localhost:5097
```

Reference in code:
```typescript
const apiUrl = import.meta.env.VITE_API_BASE_URL
```

### Tailwind CSS

Configured in `tailwind.config.js`

```javascript
module.exports = {
  content: ['./index.html', './src/**/*.{vue,js,ts}'],
  theme: {
    extend: {},
  },
  plugins: [],
}
```

Apply global styles in `src/style.css`:
```css
@tailwind base;
@tailwind components;
@tailwind utilities;
```

### Vite Configuration

`vite.config.ts` - Build and dev server settings

```typescript
import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
  plugins: [vue()],
  server: {
    port: 5173,
    // Proxy API calls to backend
    proxy: {
      '/api': {
        target: 'http://localhost:5097',
        changeOrigin: true,
      }
    }
  }
})
```

## API Integration

### Axios Setup

`src/api/client.ts`:
```typescript
import axios from 'axios'

export const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || 'http://localhost:5097',
  withCredentials: true, // Include cookies
})
```

### API Service Functions

`src/api/auth.ts`:
```typescript
export const getMe = () => apiClient.get('/api/me')
export const guestLogin = () => apiClient.post('/api/auth/guest')
export const startPhoneVerification = (phone: string) =>
  apiClient.post('/api/members/phone/start', { phone })
```

Usage in components:
```typescript
const { data: user } = await getMe()
```

## Authentication

### Auth Flow

1. **App Initialization**
   - `main.ts` mounts Vue app
   - `router.ts` checks `/api/me`

2. **If 401 Unauthorized**
   - Call `POST /api/auth/guest`
   - Set guest member in auth store
   - Retry `/api/me`

3. **Phone Verification**
   - User enters phone number
   - `POST /api/members/phone/start`
   - User enters OTP
   - `POST /api/members/phone/confirm`

4. **Register Member**
   - User completes profile
   - `POST /api/members/register`
   - Receive permanent JWT cookie

### Auth Store (Pinia)

`src/stores/auth.ts`:
```typescript
import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { Member } from '@/types/api'

export const useAuthStore = defineStore('auth', () => {
  const currentMember = ref<Member | null>(null)
  const isLoading = ref(false)

  const setCurrentMember = (member: Member | null) => {
    currentMember.value = member
  }

  return {
    currentMember,
    isLoading,
    setCurrentMember,
  }
})
```

### Route Guards

`src/router.ts`:
```typescript
router.beforeEach(async (to, from, next) => {
  const authStore = useAuthStore()
  
  try {
    const response = await getMe()
    authStore.setCurrentMember(response.data)
  } catch (error) {
    // Handle 401
    if (error.response?.status === 401) {
      // Redirect to guest login
    }
  }
  
  next()
})
```

## Component Architecture

### Single File Components (SFC)

Standard Vue 3 structure:

```vue
<template>
  <div>
    <h1>{{ title }}</h1>
    <button @click="handleClick">Click me</button>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'

interface Props {
  title: string
}

withDefaults(defineProps<Props>(), {
  title: 'Default Title'
})

const count = ref(0)

const handleClick = () => {
  count.value++
}
</script>

<style scoped>
h1 {
  color: #42b983;
}
</style>
```

### Composition API

Recommended for all new components (Vue 3):

```typescript
<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'

const items = ref<Item[]>([])

const processedItems = computed(() =>
  items.value.filter(item => item.active)
)

onMounted(async () => {
  items.value = await fetchItems()
})
</script>
```

## State Management (Pinia)

Create stores in `src/stores/`:

```typescript
import { defineStore } from 'pinia'
import { ref, computed } from 'vue'

export const useGroupStore = defineStore('groups', () => {
  const groups = ref<Group[]>([])
  const loading = ref(false)

  const activeGroups = computed(() =>
    groups.value.filter(g => g.active)
  )

  const loadGroups = async () => {
    loading.value = true
    try {
      const { data } = await getGroups()
      groups.value = data
    } finally {
      loading.value = false
    }
  }

  return {
    groups,
    loading,
    activeGroups,
    loadGroups,
  }
})
```

Usage in components:
```typescript
<script setup lang="ts">
import { useGroupStore } from '@/stores/groups'

const groupStore = useGroupStore()

onMounted(() => groupStore.loadGroups())
</script>

<template>
  <div v-if="groupStore.loading">Loading...</div>
  <div v-else>
    <div v-for="group in groupStore.activeGroups" :key="group.id">
      {{ group.name }}
    </div>
  </div>
</template>
```

## Routing

### Route Definition

`src/router.ts`:
```typescript
import { createRouter, createWebHistory } from 'vue-router'
import type { RouteRecordRaw } from 'vue-router'

const routes: RouteRecordRaw[] = [
  {
    path: '/',
    component: () => import('@/views/HomeView.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: '/login',
    component: () => import('@/views/LoginView.vue'),
  },
  {
    path: '/groups/:id',
    component: () => import('@/views/GroupDetailView.vue'),
    meta: { requiresAuth: true }
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router
```

### Navigation Guards

```typescript
router.beforeEach((to, from, next) => {
  if (to.meta.requiresAuth && !authStore.isLoggedIn) {
    next('/login')
  } else {
    next()
  }
})
```

### Programmatic Navigation

```typescript
<script setup lang="ts">
import { useRouter } from 'vue-router'

const router = useRouter()

const goToGroup = (groupId: string) => {
  router.push(`/groups/${groupId}`)
}
</script>
```

## Styling with Tailwind CSS

### Utility Classes

```vue
<div class="flex items-center justify-between bg-blue-500 p-4 rounded-lg">
  <h2 class="text-xl font-bold text-white">Title</h2>
  <button class="bg-blue-700 hover:bg-blue-800 text-white px-4 py-2 rounded">
    Action
  </button>
</div>
```

### Responsive Design

```vue
<div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
  <div v-for="item in items" :key="item.id" class="p-4 border rounded">
    {{ item.name }}
  </div>
</div>
```

### Dark Mode

Add to `tailwind.config.js`:
```javascript
module.exports = {
  darkMode: 'class', // or 'media'
  // ...
}
```

Usage:
```vue
<div class="bg-white dark:bg-gray-900 text-black dark:text-white">
  Content
</div>
```

## Type Safety

### Define API Types

`src/types/api.ts`:
```typescript
export interface Member {
  id: string
  name: string
  email: string
  phone: string
  role: 'admin' | 'leader' | 'member'
}

export interface Group {
  id: string
  name: string
  description: string
  accessType: 'public' | 'protected' | 'private'
}

export interface Page {
  id: string
  title: string
  content: string
  published: boolean
}
```

Use in components:
```typescript
<script setup lang="ts">
import type { Member } from '@/types/api'

interface Props {
  member: Member
}

defineProps<Props>()
</script>
```

## Development

### Hot Module Replacement (HMR)

Vite provides instant updates during development:
```bash
npm run dev
```

Save a file and see changes instantly, even preserving component state.

### Debugging

#### Browser DevTools

1. Open Chrome/Firefox DevTools (F12)
2. Vue DevTools extension (recommended)
3. Inspector tab to inspect components
4. Console for logging

#### VS Code Debugging

Install [Debugger for Firefox](https://marketplace.visualstudio.com/items?itemName=Firefox.debugger) or [Debugger for Chrome](https://marketplace.visualstudio.com/items?itemName=msjsdiag.debugger-for-chrome)

`.vscode/launch.json`:
```json
{
  "version": "0.2.0",
  "configurations": [
    {
      "type": "chrome",
      "request": "launch",
      "name": "Launch Chrome",
      "url": "http://localhost:5173",
      "webRoot": "${workspaceFolder}/frontend/alife-web"
    }
  ]
}
```

## Building for Production

### Optimization

The `vue-tsc -b` step in build process:
- Type-checks entire project
- Reports any TS errors before build

```bash
npm run build
```

Output in `dist/`:
- Minified JavaScript bundles
- Optimized CSS
- Static assets

### Deployment

Deploy `dist/` folder to any static host:
- Vercel
- Netlify
- GitHub Pages
- AWS S3 + CloudFront
- Your own web server

Ensure:
1. Backend API URL configured
2. CORS headers allow frontend origin
3. SPA routing configured (all routes → index.html)

## Environment Configuration

### Development

```env
VITE_API_BASE_URL=http://localhost:5097
VUE_DEVTOOLS=true
```

### Production

```env
VITE_API_BASE_URL=https://api.example.com
```

## Useful Commands

```bash
# Development server with HMR
npm run dev

# Type-check + build
npm run build

# Preview production build
npm run preview

# Install dependencies
npm install

# Update packages
npm update

# List outdated packages
npm outdated
```

## Dependencies

Check `package.json` for complete dependency list:

**Production:**
- vue ^3.5
- vue-router ^4.6
- pinia ^3.0
- axios ^1.13
- tailwindcss ^3.4

**Development:**
- vite ^7.3
- typescript ~5.9
- @vitejs/plugin-vue ^6.0
- tailwindcss utilities

Install new packages:
```bash
npm install package-name
npm install -D dev-package-name
```

## Best Practices

### Component Organization

- Keep components small and focused
- Props for input, emits for output
- Use TypeScript for type safety
- Scoped styles to avoid conflicts

### State Management

- Use Pinia for global state
- Component state with `ref` or `reactive`
- Computed for derived state
- Actions for side effects

### Performance

- Lazy load routes
- Use `v-show` vs `v-if` appropriately
- Memoize expensive computations
- Debounce API calls

### Security

- Sanitize user input
- Use HTTPS in production
- Never store sensitive data in localStorage
- CSRF tokens for state-changing requests

## Troubleshooting

### CORS Errors

**Error:** Access to XMLHttpRequest blocked by CORS policy

**Solution:**
1. Ensure backend CORS is configured correctly
2. Frontend origin must be in CORS whitelist
3. `withCredentials: true` required for cookies

### Wrong API Base URL

If requests go to port 5000 while API runs on 5097, set:

```env
VITE_API_BASE_URL=http://localhost:5097
```

### Port 5173 Already in Use

```bash
npm run dev -- --port 5174
```

### API 401 Unauthorized

**Cookie issue:**
- Ensure `withCredentials: true` on all requests
- Check CORS `Access-Control-Allow-Credentials: true`
- Verify cookie SameSite settings

### Type Errors in IDE

```bash
npm run build  # Full type check including generated files
```

## Related Documentation

- [Vue 3 Docs](https://vuejs.org/)
- [Vite Docs](https://vitejs.dev/)
- [Tailwind CSS](https://tailwindcss.com/)
- [Pinia Docs](https://pinia.vuejs.org/)
- [Vue Router](https://router.vuejs.org/)
- [Axios Docs](https://axios-http.com/)
- [Architecture Overview](../docs/architecture.md)
- [Backend API](../backend/README.md)

