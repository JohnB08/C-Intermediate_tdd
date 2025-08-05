import requests
import json
url = "http://localhost:5038/api/media"

"""
typeOfMedia = input(str("type of media: "))
title = input(str("title: "))
genre = input(str("genre: "))
"""

# print("Running GET Request: ")
# get_res = requests.get("http://localhost:5038/api/media/1")
# print(get_res.text)


def get_by_id(id):
    _url = f"http://localhost:5038/api/media/{id}"
    get = requests.get(_url)
    return get.text

res = get_by_id(5)
print(res)

