import json
from urllib.request import urlopen

def get(route):
    with urlopen("http://localhost:5204" + route, timeout=5) as response:
        return json.load(response)

assert get("/health/live")["status"] == "live"
assert get("/api/v1/demo")["results"] == ['POL-01 · Confirm parts before pickup']
print("Automotive-AI-Assistant smoke checks passed")
