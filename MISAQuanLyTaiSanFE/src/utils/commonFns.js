/**
 * Hàm kiểm tra giá trị rỗng
 * @param {*} value
 * @returns {Boolean}
 */
export const isEmpty = (value) => {
  if (value === null || value === undefined) return true
  if (typeof value === 'string' && value.trim() === '') return true
  if (Array.isArray(value) && value.length === 0) return true
  if (typeof value === 'object' && Object.keys(value).length === 0) return true
  return false
}

/**
 * Hàm debounce
 * @param {Function} func
 * @param {Number} wait
 * @returns {Function}
 */
export const debounce = (func, wait = 300) => {
  let timeout
  return function executedFunction(...args) {
    const later = () => {
      clearTimeout(timeout)
      func(...args)
    }
    clearTimeout(timeout)
    timeout = setTimeout(later, wait)
  }
}

/**
 * Hàm validate email
 * @param {String} email
 * @returns {Boolean}
 */
export const validateEmail = (email) => {
  const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
  return re.test(email)
}

/**
 * Hàm validate số điện thoại
 * @param {String} phone
 * @returns {Boolean}
 */
export const validatePhone = (phone) => {
  const re = /^[0-9]{10,11}$/
  return re.test(phone.replace(/\s/g, ''))
}

/**
 * Hàm copy object
 * @param {Object} obj
 * @returns {Object}
 */
export const deepCopy = (obj) => {
  return JSON.parse(JSON.stringify(obj))
}

/**
 * Hàm tạo mã tự động
 * @param {String} prefix
 * @param {Number} lastNumber
 * @param {Number} padding
 * @returns {String}
 */
export const generateCode = (prefix = 'TS', lastNumber = 0, padding = 5) => {
  const nextNumber = lastNumber + 1
  const numberString = String(nextNumber).padStart(padding, '0')
  return `${prefix}${numberString}`
}

/**
 * Hàm so sánh 2 giá trị (deep comparison)
 * @param {*} a
 * @param {*} b
 * @returns {Boolean}
 */
export const isEqual = (a, b) => {
  return JSON.stringify(a) === JSON.stringify(b)
}
