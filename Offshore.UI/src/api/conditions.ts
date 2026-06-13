import apiClient from './client'

export interface Conditions {
  spotId: number
  fetchedAt: string
  swellHeight: number
  swellPeriod: number
  swellDirection: number
  windSpeed: number
  windDirection: number
  tideLevel: number
  score: number
}

export interface ForecastSlot {
  hour: number
  swellHeight: number
  swellPeriod: number
  windSpeed: number
  windDirection: number
  score: number
}

export interface DayForecast {
  date: string
  maxScore: number
  slots: ForecastSlot[]
}

export const conditionsApi = {
  getConditions: (spotId: number) =>
    apiClient.get<Conditions>(`/api/v1/conditions/${spotId}`).then(r => r.data),
  getForecast: (spotId: number) =>
    apiClient.get<ForecastSlot[]>(`/api/v1/conditions/${spotId}/forecast`).then(r => r.data),
  getMultiDayForecast: (spotId: number) =>
    apiClient.get<DayForecast[]>(`/api/v1/conditions/${spotId}/multiday`).then(r => r.data),
}
