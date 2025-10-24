import smtplib
from email.mime.text import MIMEText
import sys

sender = "Nikita.Tarasov1234@yandex.ru"
recipient = sys.argv[4]
password = "utvvjeisdqdsublk"
subject = "Ваш заказ оформлен!"
body = f"""
Здравствуйте, {sys.argv[1]} {sys.argv[2]}!

Ваш заказ оформлен и будет доставлен по адресу {sys.argv[3]}

С уважением,
Администрация магазина
"""

msg = MIMEText(body)
msg['Subject'] = subject
msg['From'] = sender
msg['To'] = recipient

try:
    with smtplib.SMTP('smtp.yandex.ru', 587) as server:
        server.starttls()
        server.login(sender, password)
        server.send_message(msg)
        print("Письмо отправлено через STARTTLS!")
except Exception as e:
    print(f"Ошибка: {e} mail:{sys.argv[3]} adress:{sys.argv[2]} name:{sys.argv[1]}")