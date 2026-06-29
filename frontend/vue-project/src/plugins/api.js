import axios from "axios";
// Создаем изолированный инстанс Axios со своими настройками
const apiClient = axios.create({
  // Базовый URL вашего API. В будущем его легко поменять здесь или вынести в .env
  baseURL: "https://localhost:7215/api",
  timeout: 10000, // Таймаут запроса (10 секунд)
  headers: {
    "Content-Type": "application/json",
    Accept: "application/json",
    "Access-Control-Allow-Origin": "*",
  },
});

// (Опционально) Здесь можно добавить перехватчики (interceptors)
apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    // Глобальная обработка ошибок (например, если сервер недоступен)
    console.error(
      "Глобальная ошибка API:",
      error.response?.status || error.message
    );
    return Promise.reject(error);
  }
);

export default apiClient;
