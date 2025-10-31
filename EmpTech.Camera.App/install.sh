#!/bin/bash
# install.sh - 安装 EmpCamera 程序并创建桌面快捷方式
# 适配：银河麒麟 / Ubuntu / Debian / UKUI 桌面环境
# 特点：安装后文件归属于当前用户，无锁图标，桌面可双击启动

APP_NAME="Camera2931A2"
APP_EXECUTABLE="EmpTech.Camera.App"  # Avalonia 程序名称
INSTALL_DIR="/opt/Emperor/bin/$APP_NAME"
SYSTEM_DESKTOP_FILE="/usr/share/applications/$APP_NAME.desktop"
PUBLISH_DIR="./publish"  # 发布目录

echo "🔧 正在安装 $APP_NAME..."

# 检查 root 权限
if [ "$EUID" -ne 0 ]; then
    echo "❌ 请使用 sudo 运行此脚本: sudo ./install.sh"
    exit 1
fi

# 获取当前登录用户
CURRENT_USER=$(logname)
USER_HOME=$(eval echo "~$CURRENT_USER")

# 自动检测桌面目录（兼容中英文）
if command -v xdg-user-dir >/dev/null 2>&1; then
    DESKTOP_DIR=$(sudo -u "$CURRENT_USER" xdg-user-dir DESKTOP)
else
    DESKTOP_DIR="$USER_HOME/桌面"
    [ ! -d "$DESKTOP_DIR" ] && DESKTOP_DIR="$USER_HOME/Desktop"
fi

# 检查发布目录是否存在
if [ ! -d "$PUBLISH_DIR" ]; then
    echo "❌ 找不到发布目录: $PUBLISH_DIR"
    echo "👉 请先执行: dotnet publish -c Release -r linux-x64 --self-contained"
    exit 1
fi

# 检查可执行文件
if [ ! -f "$PUBLISH_DIR/$APP_EXECUTABLE" ]; then
    echo "❌ 在 $PUBLISH_DIR 中找不到可执行文件 $APP_EXECUTABLE"
    echo "👉 当前目录文件如下:"
    ls -la "$PUBLISH_DIR"
    exit 1
fi

# 创建安装目录
echo "📂 创建安装目录: $INSTALL_DIR"
mkdir -p "$INSTALL_DIR"

# 复制文件
echo "📋 复制文件到 $INSTALL_DIR..."
cp -r "$PUBLISH_DIR"/* "$INSTALL_DIR"/

# 设置执行权限（当前用户也有）
echo "🔑 设置执行权限..."
chmod +x "$INSTALL_DIR/$APP_EXECUTABLE"
chmod -R 755 "$INSTALL_DIR"

# 👇 关键：让当前用户拥有安装目录的所有权
echo "🧍 赋予当前用户 $CURRENT_USER 所有权限..."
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

# 设置 desktop 文件权限
chmod 644 "$SYSTEM_DESKTOP_FILE"

# 更新菜单缓存
echo "🔄 更新应用菜单..."
update-desktop-database /usr/share/applications/ 2>/dev/null || true

# 创建桌面快捷方式
if [ -d "$DESKTOP_DIR" ]; then
    USER_DESKTOP_FILE="$DESKTOP_DIR/$APP_NAME.desktop"
    echo "🖱️ 创建桌面快捷方式: $USER_DESKTOP_FILE"
    cp "$SYSTEM_DESKTOP_FILE" "$USER_DESKTOP_FILE"

    # 修复所有权与执行权限
    chown "$CURRENT_USER":"$CURRENT_USER" "$USER_DESKTOP_FILE"
    chmod +x "$USER_DESKTOP_FILE"
else
    echo "⚠️ 未找到桌面目录，跳过桌面图标创建。"
fi

echo ""
echo "✅ 安装完成！"
echo "📦 程序路径: $INSTALL_DIR"
echo "🧭 菜单文件: $SYSTEM_DESKTOP_FILE"
echo "🖥️ 桌面图标: $USER_DESKTOP_FILE"
echo ""
echo "💡 提示："
echo "   - 程序文件由用户 $CURRENT_USER 拥有，无锁图标。"
echo "   - 如果桌面图标显示灰色，请右键选择“信任此启动器”。"
echo ""
