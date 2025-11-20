/**
 * Hàm xử lý toggle sidebar
 * @param {Boolean} isCollapsed
 * @returns {Boolean}
 */
export const toggleSidebar = (isCollapsed) => {
  return !isCollapsed
}

/**
 * Hàm lưu trạng thái sidebar vào localStorage
 * @param {Boolean} isCollapsed
 */
export const saveSidebarState = (isCollapsed) => {
  localStorage.setItem('sidebarCollapsed', JSON.stringify(isCollapsed))
}

/**
 * Hàm lấy trạng thái sidebar từ localStorage
 * @returns {Boolean}
 */
export const getSidebarState = () => {
  const saved = localStorage.getItem('sidebarCollapsed')
  return saved ? JSON.parse(saved) : false
}
