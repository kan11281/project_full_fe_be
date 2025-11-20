/**
 * Hàm validate trường bắt buộc
 * @param {*} value
 * @param {String} fieldName
 * @returns {String}
 */
export const validateRequired = (value, fieldName) => {
  if (value === null || value === undefined || value === '') {
    return `Cần phải nhập thông tin ${fieldName}`
  }
  return ''
}

/**
 * Hàm validate tỷ lệ hao mòn phải bằng 1/số năm sử dụng
 * @param {Number} depreciationRate
 * @param {Number} yearsOfUse
 * @returns {String}
 */
export const validateDepreciationRate = (depreciationRate, yearsOfUse) => {
  if (yearsOfUse === 0) return ''
  const expectedRate = 1 / yearsOfUse
  if (Math.abs(depreciationRate - expectedRate) > 0.001) {
    return 'Tỷ lệ hao mòn phải bằng 1/Số năm sử dụng'
  }
  return ''
}

/**
 * Hàm validate hao mòn năm phải nhỏ hơn hoặc bằng nguyên giá
 * @param {Number} annualDepreciation
 * @param {Number} originalPrice
 * @returns {String}
 */
export const validateAnnualDepreciation = (annualDepreciation, originalPrice) => {
  if (annualDepreciation > originalPrice) {
    return 'Hao mòn năm phải nhỏ hơn hoặc bằng nguyên giá'
  }
  return ''
}

/**
 * Hàm validate số dương
 * @param {Number} value
 * @param {String} fieldName
 * @returns {String}
 */
export const validatePositiveNumber = (value, fieldName) => {
  if (value === null || value === undefined || value === '') {
    return `Cần phải nhập thông tin ${fieldName}`
  }
  const numValue = Number(value)
  if (isNaN(numValue) || numValue < 0) {
    return `${fieldName} phải là số dương`
  }
  return ''
}
