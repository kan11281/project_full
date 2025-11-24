/**
 * Hàm xử lý toggle sidebar
 * @param {Boolean} isCollapsed
 * @returns {Boolean}
 *  * createdby: NXBac - 19.11.2025
 */
export const toggleSidebar = (isCollapsed) => {
  return !isCollapsed
}

/**
 * Hàm lưu trạng thái sidebar vào localStorage
 * @param {Boolean} isCollapsed
 *  * createdby: NXBac - 19.11.2025
 */
export const saveSidebarState = (isCollapsed) => {
  localStorage.setItem('sidebarCollapsed', JSON.stringify(isCollapsed))
}

/**
 * Hàm lấy trạng thái sidebar từ localStorage
 * @returns {Boolean}
 *  * createdby: NXBac - 19.11.2025
 */
export const getSidebarState = () => {
  const saved = localStorage.getItem('sidebarCollapsed')
  return saved ? JSON.parse(saved) : false
}
