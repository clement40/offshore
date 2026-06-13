import apiClient from './client'
import type { Spot } from './spots'

export const userSpotsApi = {
  getFavorites: () =>
    apiClient.get<Spot[]>('/api/v1/user-spots').then(r => r.data),

  addFavorite: (spotId: number) =>
    apiClient.post(`/api/v1/user-spots/${spotId}`),

  removeFavorite: (spotId: number) =>
    apiClient.delete(`/api/v1/user-spots/${spotId}`),
}
