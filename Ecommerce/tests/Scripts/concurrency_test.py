import threading, requests
from concurrent.futures import ThreadPoolExecutor


base_url = "http://localhost:5032"
orders_url = "/api/orders"

barrier = threading.Barrier(2)

def post_order(data):
    barrier.wait()
    return requests.post(f"{base_url}{orders_url}",json=data)


order_item = {
            "productId": 4,
            "quantity": 8,

        }

data = {
        "customerId": 1,
        "items": [order_item]
    }

with ThreadPoolExecutor(max_workers=2) as executor:
    futures = [executor.submit(post_order, data) for _ in range(2)]
    for f in futures:
        res = f.result()
        print(res.status_code,res.json() )