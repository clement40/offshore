import apiClient from './client'

export interface Spot {
  id: number
  name: string
  city: string
  latitude: number
  longitude: number
  breakType: string
  idealOrientations: string[]
}

export interface SpotRequest {
  name: string
  latitude: number
  longitude: number
  breakType: string
  idealOrientations: string[]
}

export const spotsApi = {
  getAll: () => apiClient.get<Spot[]>('/api/v1/spots').then(r => r.data),
  getById: (id: number) => apiClient.get<Spot>(`/api/v1/spots/${id}`).then(r => r.data),
  create: (data: SpotRequest) => apiClient.post<Spot>('/api/v1/spots', data).then(r => r.data),
  update: (id: number, data: SpotRequest) => apiClient.put<Spot>(`/api/v1/spots/${id}`, data).then(r => r.data),
  delete: (id: number) => apiClient.delete(`/api/v1/spots/${id}`),
}
