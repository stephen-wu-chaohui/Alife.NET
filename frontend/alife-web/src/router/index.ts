import { createRouter, createWebHistory } from 'vue-router'
import type { RouteRecordRaw } from 'vue-router'
import HomeView from '../views/HomeView.vue'
import GroupDetailView from '../views/GroupDetailView.vue'
import GroupManageView from '../views/GroupManageView.vue'
import PageView from '../views/PageView.vue'
import PageEditorView from '../views/PageEditorView.vue'
import OnboardingView from '../views/OnboardingView.vue'
import AdminView from '../views/AdminView.vue'
import SermonsView from '../views/SermonsView.vue'
import { useAuthStore } from '../stores/auth'

const routes: RouteRecordRaw[] = [
  { path: '/', name: 'home', component: HomeView },
  { path: '/groups/:groupId', name: 'group-detail', component: GroupDetailView },
  {
    path: '/groups/:groupId/manage',
    name: 'group-manage',
    component: GroupManageView,
    meta: { requiresLeaderAccess: true },
  },
  { path: '/pages/:slug', name: 'page-view', component: PageView },
  { path: '/sermons', name: 'sermons', component: SermonsView },
  { path: '/groups/:groupId/pages/new', name: 'page-create', component: PageEditorView },
  { path: '/pages/:pageId/edit', name: 'page-edit', component: PageEditorView },
  { path: '/onboarding', name: 'onboarding', component: OnboardingView },
  { path: '/admin', name: 'admin', component: AdminView, meta: { requiresAdmin: true } },
]

export const router = createRouter({
  history: createWebHistory(),
  routes,
})

router.beforeEach(async (to) => {
  const auth = useAuthStore()

  if (!auth.me) {
    try {
      await auth.bootstrap()
    } catch {
      if (to.path === '/onboarding') {
        return true
      }

      return true
    }
  }

  if (to.path === '/onboarding') {
    return auth.isGuest ? true : '/'
  }

  if (to.meta.requiresAdmin && !auth.me?.isAdmin) {
    return '/'
  }

  if (to.meta.requiresLeaderAccess) {
    const groupId = typeof to.params.groupId === 'string' ? to.params.groupId : ''
    if (!groupId || !auth.hasLeaderAccess(groupId)) {
      return groupId ? `/groups/${groupId}` : '/'
    }
  }

  return true
})
