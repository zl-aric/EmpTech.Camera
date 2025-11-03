#!/bin/bash
# install.sh - 安装 EmpCamera 程序、创建桌面快捷方式并开机自启

APP_NAME="Camera2931A2"
APP_EXECUTABLE="EmpTech.Camera.App"
INSTALL_DIR="/opt/Emperor/bin/$APP_NAME"
SYSTEM_DESKTOP_FILE="/usr/share/applications/$APP_NAME.desktop"
PUBLISH_DIR="./publish"

echo "🔧 正在安装 $APP_NAME..."

if [ "$EUID" -ne 0 ]; then
    echo "❌ 请使用 sudo 运行此脚本: sudo ./install.sh"
    exit 1
fi

CURRENT_USER=$(logname)
USER_HOME=$(eval echo "~$CURRENT_USER")

# 自动检测桌面目录
if command -v xdg-user-dir >/dev/null 2>&1; then
    DESKTOP_DIR=$(sudo -u "$CURRENT_USER" xdg-user-dir DESKTOP)
else
    DESKTOP_DIR="$USER_HOME/桌面"
    [ ! -d "$DESKTOP_DIR" ] && DESKTOP_DIR="$USER_HOME/Desktop"
fi

if [ ! -d "$PUBLISH_DIR" ]; then
    echo "❌ 找不到发布目录: $PUBLISH_DIR"
    echo "👉 请先执行: dotnet publish -c Release -r linux-x64 --self-contained"
    exit 1
fi

if [ ! -f "$PUBLISH_DIR/$APP_EXECUTABLE" ]; then
    echo "❌ 在 $PUBLISH_DIR 中找不到可执行文件 $APP_EXECUTABLE"
    ls -la "$PUBLISH_DIR"
    exit 1
fi

mkdir -p "$INSTALL_DIR"
cp -r "$PUBLISH_DIR"/* "$INSTALL_DIR"/
chmod +x "$INSTALL_DIR/$APP_EXECUTABLE"
chmod -R 755 "$INSTALL_DIR"
chown -R "$CURRENT_USER":"$CURRENT_USER" "$INSTALL_DIR"

# 创建系统菜单项
echo "🖥️ 创建系统菜单项: $SYSTEM_DESKTOP_FILE"
cat > "$SYSTEM_DESKTOP_FILE" << EOF
[Desktop Entry]
Version=1.0
Type=Application
Name=EmpCamera
Name[zh_CN]=雄帝自助照相系统
GenericName=Self-Service Photo System
GenericName[zh_CN]=自助照相系统
Comment=Self-service photo capture system
Comment[zh_CN]=雄帝自助照相系统
Exec=$INSTALL_DIR/$APP_EXECUTABLE
Path=$INSTALL_DIR/
Icon=$INSTALL_DIR/icon.png
Categories=Graphics;Photography;Utility;
Terminal=false
StartupNotify=false
StartupWMClass=EmpTech.Camera.App
MimeType=
Keywords=photo;camera;capture;id photo;
Keywords[zh_CN]=照相;相机;拍照;证件照;
EOF

chmod 644 "$SYSTEM_DESKTOP_FILE"
update-desktop-database /usr/share/applications/ 2>/dev/null || true

# 创建桌面快捷方式
if [ -d "$DESKTOP_DIR" ]; then
    USER_DESKTOP_FILE="$DESKTOP_DIR/$APP_NAME.desktop"
    echo "🖱️ 创建桌面快捷方式: $USER_DESKTOP_FILE"
    cp "$SYSTEM_DESKTOP_FILE" "$USER_DESKTOP_FILE"
    chown "$CURRENT_USER":"$CURRENT_USER" "$USER_DESKTOP_FILE"
    chmod +x "$USER_DESKTOP_FILE"
else
    echo "⚠️ 未找到桌面目录，跳过桌面图标创建。"
fi

# 创建开机自启
AUTOSTART_DIR="$USER_HOME/.config/autostart"
mkdir -p "$AUTOSTART_DIR"
AUTOSTART_FILE="$AUTOSTART_DIR/$APP_NAME.desktop"

echo "🚀 创建开机自启: $AUTOSTART_FILE"
cp "$SYSTEM_DESKTOP_FILE" "$AUTOSTART_FILE"
chown "$CURRENT_USER":"$CURRENT_USER" "$AUTOSTART_FILE"
chmod 644 "$AUTOSTART_FILE"
chmod +x "$AUTOSTART_FILE"

echo ""
echo "✅ 安装完成！"
echo "📦 程序路径: $INSTALL_DIR"
echo "🧭 菜单文件: $SYSTEM_DESKTOP_FILE"
echo "🖥️ 桌面图标: $USER_DESKTOP_FILE"
echo "🌅 开机自启: $AUTOSTART_FILE"
