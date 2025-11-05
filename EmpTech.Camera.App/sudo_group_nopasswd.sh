#!/bin/bash
# =====================================================
# 自动为 %sudo 组启用 sudo 免密配置
# 写入 /etc/sudoers.d/nopasswd
# =====================================================

# 必须以 root 权限执行
if [ "$EUID" -ne 0 ]; then
  echo "❌ 请使用 root 权限运行，例如：sudo $0"
  exit 1
fi

# 写入配置文件
echo "%sudo ALL=(ALL:ALL) NOPASSWD:ALL" > /etc/sudoers.d/nopasswd

# 设置安全权限
chmod 440 /etc/sudoers.d/nopasswd

# 验证语法
if visudo -cf /etc/sudoers.d/nopasswd >/dev/null; then
  echo "✅ 已为 %sudo 组启用 sudo 免密配置"
  echo "ℹ️ 现在属于 sudo 组的用户执行 sudo 时将不再提示密码。"
else
  echo "❌ sudoers 配置语法错误，请检查 /etc/sudoers.d/nopasswd"
  rm -f /etc/sudoers.d/nopasswd
  exit 1
fi
