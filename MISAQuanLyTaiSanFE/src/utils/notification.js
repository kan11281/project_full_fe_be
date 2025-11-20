import { ref, readonly } from 'vue'

const notifications = ref([])
let notificationId = 0

const addNotification = (notification) => {
const id = ++notificationId
const newNotification = {
id,
type: notification.type || 'info',
title: notification.title || '',
 message: notification.message || '',
duration: notification.duration !== undefined ? notification.duration : 3000,
...notification,
}
 notifications.value.push(newNotification)

 if (newNotification.duration > 0) {
 setTimeout(() => {
 removeNotification(id)
 }, newNotification.duration)
}
 return id
}

/**
* Xóa thông báo khỏi danh sách
* @param {number} id - ID của thông báo cần xóa
*/
const removeNotification = (id) => {
 const index = notifications.value.findIndex((n) => n.id === id)
 if (index > -1) {
 notifications.value.splice(index, 1)
 }
}

const showSuccess = (message, title = 'Thành công') => {
 return addNotification({ type: 'success', title, message })
}

const showError = (message, title = 'Lỗi') => {
 return addNotification({ type: 'error', title, message, duration: 0 })
}

const showWarning = (message, title = 'Cảnh báo') => {
 return addNotification({ type: 'warning', title, message, duration: 0 }) // Set duration 0 for warning to require manual close
}

const showInfo = (message, title = 'Thông tin') => {
 return addNotification({ type: 'info', title, message, duration: 3000 })
}

export function getNotifications() {
 return readonly(notifications)
}
// Export trực tiếp để dễ dùng trong component
export { removeNotification, showSuccess, showError, showWarning, showInfo }

export function useNotification() {
return {
// State (Readonly để đảm bảo tính nhất quán)
 notifications: readonly(notifications),
 // Methods
 removeNotification,
 showSuccess,
 showError,
 showWarning,
 showInfo,
 }
}