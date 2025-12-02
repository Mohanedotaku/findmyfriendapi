# 🚀 How to Run FindMyFriend API with Ngrok

## Simple 2-Step Process

### Step 1: Start Ngrok (in a separate terminal)

Open PowerShell or Command Prompt and run:

```bash
ngrok http 5000 --authtoken=31Btonxrq2YsHeZIdK7PkJ26ImW_6JJr4yPfARE8JJy6TFMuf
```

Keep this window open! You'll see the ngrok URL displayed there.

### Step 2: Run the API in Visual Studio

Click the "Run" button in Visual Studio IDE.

The API will automatically detect ngrok and display the public URL in the console!

## What You'll See

**In the API console:**

```
================================================================================
🌍 NGROK PUBLIC URL
================================================================================
📱 Public URL: https://xxxx-xxxx.ngrok-free.app
📱 API Base: https://xxxx-xxxx.ngrok-free.app/api
📊 Dashboard: http://localhost:4040
================================================================================
```

## For Your Flutter App

Copy the **API Base** URL and use it in your Flutter app:

```dart
static const String baseUrl = 'https://YOUR-NGROK-URL.ngrok-free.app/api';
```

## Troubleshooting

**If ngrok command not found:**

1. Reinstall ngrok: `winget install Ngrok.Ngrok`
2. Restart your terminal
3. Try again

**If API doesn't show ngrok URL:**

- Make sure ngrok is running BEFORE starting the API
- Check ngrok dashboard at http://localhost:4040

## Your Ngrok Auth Token

`31Btonxrq2YsHeZIdK7PkJ26ImW_6JJr4yPfARE8JJy6TFMuf`
