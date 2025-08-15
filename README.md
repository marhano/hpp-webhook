# hpp-webhook

## how to test
1. run this project and navigate to https://localhost:44348/Webhook/Portal?vin=6233123412341234 (_change the vin if needed_)
2. use postman to call the webhook url: https://localhost:44348/Webhook/Receive (_change the port to your port_)
3. use the sample request from the notification message docs

if they match then a modal should pop up.

**note**: if expired before calling the webhook it should not show the success modal.

