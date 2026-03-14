export type Membership = {
  groupId: string
  status: 'Invited' | 'Requested' | 'Approved' | 'Rejected' | 'Removed'
  role: 'Member' | 'CoLeader' | 'Leader'
}

export type MeResponse = {
  id: string
  displayName?: string
  sex?: string
  age?: number
  email?: string
  phoneE164?: string
  isGuest: boolean
  isRegistered: boolean
  isAdmin: boolean
  memberships: Membership[]
}
