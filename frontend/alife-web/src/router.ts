import { createRouter, createWebHistory } from 'vue-router'
import HomeView from './views/HomeView.vue'
import OnboardingView from './views/OnboardingView.vue'
import GroupsView from './views/GroupsView.vue'
import GroupDetailView from './views/GroupDetailView.vue'
import GroupManageView from './views/GroupManageView.vue'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', component: HomeView },
    { path: '/onboarding', component: OnboardingView },
    { path: '/groups', component: GroupsView },
    { path: '/groups/:id', component: GroupDetailView, props: true },
    { path: '/groups/:id/manage', component: GroupManageView, props: true },
  ],
})
