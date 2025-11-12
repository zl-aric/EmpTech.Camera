#!/bin/bash

# 程序的完整路径
FULL_PROCESS_PATH="/opt/Emperor/bin/Camera2931A2/EmpTech.Camera.App"

# 检查确切路径的进程是否在运行
if pgrep -f "$FULL_PROCESS_PATH" > /dev/null; then
    echo "雄帝自助照相系统已经在运行中"
    
    # 激活现有窗口
    if command -v wmctrl >/dev/null 2>&1; then
        wmctrl -a "雄帝自助照相系统"
    fi
    exit 0
fi

cd /opt/Emperor/bin/Camera2931A2
chmod +x EmpTech.Camera.App
./EmpTech.Camera.App
