import apiClient from './client'

export interface ConditionsSnapshot {
  swellHeight: number
  swellPeriod: number
  windSpeed: number
  score: number
}

export interface Session {
  id: number
  spotId: number
  spotName: string
  sessionDate: string       // "YYYY-MM-DD"
  startTime: string | null  // "HH:MM:SS" ou null
  endTime: string | null
  predictedScore: number
  realScore: number
  comment: string | null
  conditions: ConditionsSnapshot
}

export interface SessionRequest {
  spotId: number
  sessionDate: string       // "YYYY-MM-DD"
  startTime: string | null  // "HH:MM" ou null
  endTime: string | null
  realScore: number
  comment: string | null
}

export const sessionsApi = {
  create: (data: SessionRequest) =>
    apiClient.post<Session>('/api/v1/sessions', data).then(r => r.data),
  getAll: () =>
    apiClient.get<Session[]>('/api/v1/sessions').then(r => r.data),
  update: (id: number, data: { sessionDate: string; startTime: string | null; endTime: string | null; realScore: number; comment: string | null }) =>
    apiClient.put<Session>(`/api/v1/sessions/${id}`, data).then(r => r.data),
  delete: (id: number) =>
    apiClient.delete(`/api/v1/sessions/${id}`),
}
