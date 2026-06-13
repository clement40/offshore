import axios from 'axios'

type TokenGetter = () => Promise<string | null>
let _getToken: TokenGetter | null = null

export const setGetToken = (fn: TokenGetter | null) => { _getToken = fn }

const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? 'http://localhost:5117',
})

apiClient.interceptors.request.use(async config => {
  if (_getToken) {
    const token = await _getToken()
    if (token) config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

export default apiClient
