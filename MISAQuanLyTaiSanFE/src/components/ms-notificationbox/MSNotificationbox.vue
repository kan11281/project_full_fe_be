<template>
  <TransitionGroup name="notification-slide" tag="div" class="ms-notification-container">
    <div
      v-for="notification in notifications"
      :key="notification.id"
      :class="['ms-notificationbox__item', `ms-notificationbox__item--${notification.type}`]"
    >
      <div class="ms-notificationbox__icon">
        <i :class="getIconClass(notification.type)"></i>
      </div>

      <div class="ms-notificationbox__content">
        <div v-if="notification.title" class="ms-notificationbox__title">
          {{ notification.title }}
        </div>
        <div class="ms-notificationbox__message">
          {{ notification.message }}
        </div>
      </div>

      <button
        v-if="notification.duration === 0"
        class="ms-notificationbox__close"
        @click="handleClose(notification.id)"
      >
        <i class="icon-close"></i>
      </button>
    </div>
  </TransitionGroup>
</template>

<script setup>
// THAY ĐỔI: Lấy state và hàm từ notification.js
import { computed } from 'vue'
import { getNotifications, removeNotification } from '../../utils/notification'

// Lấy danh sách thông báo (đã được làm readonly trong notification.js)
const notifications = computed(() => getNotifications().value)

/**
 * Xử lý sự kiện đóng thông báo (gọi store để xóa)
 */
const handleClose = (id) => {
  removeNotification(id)
}

const getIconClass = (type) => {
  const iconMap = {
    success: 'icon-success',
    error: 'icon-warning',
    warning: 'icon-warning',
    info: 'icon-help',
  }
  return iconMap[type] || 'icon-help'
}
</script>

<style scoped>
/* THÊM CSS CONTAINER */
.ms-notification-container {
  position: fixed;
  top: 20px;
  right: 20px;
  z-index: 9999;
  display: flex;
  flex-direction: column;
  gap: 10px;
  max-width: 350px;
}


.notification-slide-enter-active,
.notification-slide-leave-active {
  transition: all 0.5s ease;
}
.notification-slide-enter-from,
.notification-slide-leave-to {
  opacity: 0;
  transform: translateX(100%);
}
.notification-slide-move {
  transition: transform 0.5s ease;
}
.notification-slide-leave-active {
  position: absolute;
}
/* Giữ nguyên CSS item từ code gốc của bạn */
.ms-notificationbox__item {
  background-color: #ffffff;
  border-radius: 4px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  padding: 16px;
  display: flex;
  align-items: flex-start;
  gap: 12px;
  width: 350px;
  border-left: 4px solid transparent;
}
/* ... (Giữ nguyên các style khác cho item) ... */
</style>
