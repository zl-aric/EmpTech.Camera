#!/bin/bash

APP_NAME="Camera2931A2"
INSTALL_DIR="/opt/Emperor/bin/$APP_NAME"
SYSTEM_DESKTOP_FILE="/usr/share/applications/$APP_NAME.desktop"
AUTOSTART_DIR="/home/$USER/.config/autostart"

echo "🧹 正在卸载 $APP_NAME..."

# 获取当前登录用户
CURRENT_USER=$(logname)
USER_HOME=$(eval echo "~$CURRENT_USER")
DESKTOP_DIR="$USER_HOME/桌面"
[ ! -d "$DESKTOP_DIR" ] && DESKTOP_DIR="$USER_HOME/Desktop"

# 检查安装目录是否存在
if [ ! -d "$INSTALL_DIR" ]; then
    echo "❌ 安装目录不存在: $INSTALL_DIR"
    echo "👉 请检查程序是否已安装"
    exit 1
fi

# 删除安装目录
echo "🗑️ 删除安装目录: $INSTALL_DIR"
rm -rf "$INSTALL_DIR"

# 删除系统菜单项
echo "🗑️ 删除系统菜单项: $SYSTEM_DESKTOP_FILE"
if [ -f "$SYSTEM_DESKTOP_FILE" ]; then
    rm -rf "$SYSTEM_DESKTOP_FILE"
else
    echo "⚠️ 系统菜单项未找到，跳过删除。"
fi

# 删除桌面快捷方式
USER_DESKTOP_FILE="$DESKTOP_DIR/$APP_NAME.desktop"
if [ -f "$USER_DESKTOP_FILE" ]; then
    echo "🗑️ 删除桌面快捷方式: $USER_DESKTOP_FILE"
    rm -rf "$USER_DESKTOP_FILE"
else
    echo "⚠️ 桌面快捷方式未找到，跳过删除。"
fi

# 删除开机自启项
echo "🧹 删除开机自启项..."
AUTOSTART_FILE="$AUTOSTART_DIR/$APP_NAME.desktop"
if [ -f "$AUTOSTART_FILE" ]; then
    rm -rf "$AUTOSTART_FILE"
    echo "🗑️ 开机自启项已删除。"
else
    echo "⚠️ 开机自启项未找到，跳过删除。"
fi

# 更新菜单缓存
echo "🔄 更新应用菜单..."
update-desktop-database /usr/share/applications/ 2>/dev/null || true

# 检查配置文件是否存在并删除
CONFIG_DIR="/home/$CURRENT_USER/.config/$APP_NAME"
if [ -d "$CONFIG_DIR" ]; then
    echo "🧹 删除配置目录: $CONFIG_DIR"
    rm -rf "$CONFIG_DIR"
else
    echo "⚠️ 配置目录未找到，跳过删除。"
fi

echo ""
echo "✅ 卸载完成！"