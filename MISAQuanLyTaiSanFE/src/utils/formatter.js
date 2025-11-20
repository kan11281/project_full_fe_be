/**
 * Hàm định dạng số
 * @param {*} value
 * @returns {String}
 */
export const formatNumber = (value) => {
  if (value === null || value === undefined) return ''
  return new Intl.NumberFormat('vi-VN').format(value)
}

/**
 * Hàm định dạng ngày tháng
 * @param {*} value
 * @returns {String}
 */
export const formatDate = (value) => {
  if (!value) return ''
  const date = new Date(value)
  const day = String(date.getDate()).padStart(2, '0')
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const year = date.getFullYear()
  return `${day}/${month}/${year}`
}

/**
 * Hàm định dạng chuỗi
 * @param {*} value
 * @returns {String}
 */
export const formatText = (value) => {
  if (value === null || value === undefined) return ''
  return String(value)
}
