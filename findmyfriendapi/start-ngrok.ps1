# Start Ngrok for FindMyFriend API
$ngrokPath = "C:\Users\fathi\AppData\Local\Microsoft\WinGet\Links\ngrok.exe"
$authtoken = "31Btonxrq2YsHeZIdK7PkJ26ImW_6JJr4yPfARE8JJy6TFMuf"

Write-Host "🔄 Starting ngrok tunnel..."
Start-Process -FilePath $ngrokPath -ArgumentList "http", "5000", "--authtoken=$authtoken" -NoNewWindow
