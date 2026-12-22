# Отчёт: тестирование REST API
Дата: 22.12.2026 19:40
API: JSONPlaceholder. Инструмент: C#, HttpClient.

## GET: список пользователей
Запрос: GET https://jsonplaceholder.typicode.com/users

### Статус-код
200 OK (ожидался 200): проверка пройдена

### Заголовки ответа
```
Transfer-Encoding: chunked
Connection: keep-alive
access-control-allow-credentials: true
Nel: {"report_to":"cf-nel","success_fraction":0.0,"max_age":604800}
pragma: no-cache
vary: Origin, Accept-Encoding
x-content-type-options: nosniff
x-ratelimit-limit: 3600000
x-ratelimit-remaining: 3599991
x-ratelimit-reset: 1790812826
Age: 28
cf-cache-status: HIT
Server-Timing: cfCacheStatus;desc="HIT", cfEdge;dur=6,cfOrigin;dur=0
Report-To: {"group":"cf-nel","max_age":604800,"endpoints":[{"url":"https://a.nel.cloudflare.com/report/v4?s=8f%2Bj7oWhzP3unI7JwyFAvjmINZ5WfNDBh3ojqgBVZ4bwV6JScbbc4x6prj%2BMIKpc5h60jst8BBuvBtsd%2BSjwzY3ErEI5%2B9yazlbaHgjqMkaHm4ydHJeowsKwrC%2BEpipsjQ3QXg4kNN8dZDlxerRe"}]}
CF-RAY: a6e090f50f86f18a-AMS
alt-svc: h3=":443"; ma=86400
Cache-Control: max-age=43200
Date: Tue, 22 Dec 2026 16:40:04 GMT
ETag: W/"160d-1eMSsxeJRfnVLRBmYJSbCiJZ1qQ"
Server: cloudflare
X-Powered-By: Express
Content-Type: application/json; charset=utf-8
Expires: -1
```

### Тело ответа
```json
[
  {
    "id": 1,
    "name": "Leanne Graham",
    "username": "Bret",
    "email": "Sincere@april.biz",
    "address": {
      "street": "Kulas Light",
      "suite": "Apt. 556",
      "city": "Gwenborough",
      "zipcode": "92998-3874",
      "geo": {
        "lat": "-37.3159",
        "lng": "81.1496"
      }
    },
    "phone": "1-770-736-8031 x56442",
    "website": "hildegard.org",
    "company": {
      "name": "Romaguera-Crona",
      "catchPhrase": "Multi-layered client-server neural-net",
      "bs": "harness real-time e-markets"
    }
  },
  {
    "id": 2,
    "name": "Ervin Howell",
    "username": "Antonette",
    "email": "Shanna@melissa.tv",
    "address": {
      "street": "Victor Plains",
      "suite": "Suite 879",
      "city": "Wisokyburgh",
      "zipcode": "90566-7771",
      "geo": {
        "lat": "-43.9509",
        "lng": "-34.4618"
      }
    },
    "phone": "010-692-6593 x09125",
    "website": "anastasia.net",
    "company": {
      "name": "Deckow-Crist",
      "catchPhrase": "Proactive didactic contingency",
      "bs": "synergize scalable supply-chains"
    }
  },
  {
    "id": 3,
    "name": "Clementine Bauch",
    "username": "Samantha",
    "email": "Nathan@yesenia.net",
    "address": {
      "street": "Douglas Extension",
      "suite": "Suite 847",
      "city": "McKenziehaven",
      "zipcode": "59590-4157",
      "geo": {
        "lat": "-68.6102",
        "lng": "-47.0653"
      }
    },
    "phone": "1-463-123-4447",
    "website": "ramiro.info",
    "company": {
      "name": "Romaguera-Jacobson",
      "catchPhrase": "Face to face bifurcated interface",
      "bs": "e-enable strategic applications"
    }
  },
  {
    "id": 4,
    "name": "Patricia Lebsack",
    "username": "Karianne",
    "email": "Julianne.OConner@kory.org",
    "address": {
      "street": "Hoeger Mall",
      "suite": "Apt. 692",
      "city": "South Elvis",
      "zipcode": "53919-4257",
      "geo": {
        "lat": "29.4572",
        "lng": "-164.2990"
      }
    },
    "phone": "493-170-9623 x156",
    "website": "kale.biz",
    "company": {
      "name": "Robel-Corkery",
      "catchPhrase": "Multi-tiered zero tolerance productivity",
      "bs": "transition cutting-edge web services"
    }
  },
  {
    "id": 5,
    "name": "Chelsey Dietrich",
    "username": "Kamren",
    "email": "Lucio_Hettinger@annie.ca",
    "address": {
      "street": "Skiles Walks",
      "suite": "Suite 351",
      "city": "Roscoeview",
      "zipcode": "33263",
      "geo": {
        "lat": "-31.8129",
        "lng": "62.5342"
      }
    },
    "phone": "(254)954-1289",
    "website": "demarco.info",
    "company": {
      "name": "Keebler LLC",
      "catchPhrase": "User-centric fault-tolerant solution",
      "bs": "revolutionize end-to-end systems"
    }
  },
  {
    "id": 6,
    "name": "Mrs. Dennis Schulist",
    "username": "Leopoldo_Corkery",
    "email": "Karley_Dach@jasper.info",
    "address": {
      "street": "Norberto Crossing",
      "suite": "Apt. 950",
      "city": "South Christy",
      "zipcode": "23505-1337",
      "geo": {
        "lat": "-71.4197",
        "lng": "71.7478"
      }
    },
    "phone": "1-477-935-8478 x6430",
    "website": "ola.org",
    "company": {
      "name": "Considine-Lockman",
      "catchPhrase": "Synchronised bottom-line interface",
      "bs": "e-enable innovative applications"
    }
  },
  {
    "id": 7,
    "name": "Kurtis Weissnat",
    "username": "Elwyn.Skiles",
    "email": "Telly.Hoeger@billy.biz",
    "address": {
      "street": "Rex Trail",
      "suite": "Suite 280",
      "city": "Howemouth",
      "zipcode": "58804-1099",
      "geo": {
        "lat": "24.8918",
        "lng": "21.8984"
      }
    },
    "phone": "210.067.6132",
    "website": "elvis.io",
    "company": {
      "name": "Johns Group",
      "catchPhrase": "Configurable multimedia task-force",
      "bs": "generate enterprise e-tailers"
    }
  },
  {
    "id": 8,
    "name": "Nicholas Runolfsdottir V",
    "username": "Maxime_Nienow",
    "email": "Sherwood@rosamond.me",
    "address": {
      "street": "Ellsworth Summit",
      "suite": "Suite 729",
      "city": "Aliyaview",
      "zipcode": "45169",
      "geo": {
        "lat": "-14.3990",
        "lng": "-120.7677"
      }
    },
    "phone": "586.493.6943 x140",
    "website": "jacynthe.com",
    "company": {
      "name": "Abernathy Group",
      "catchPhrase": "Implemented secondary concept",
      "bs": "e-enable extensible e-tailers"
    }
  },
  {
    "id": 9,
    "name": "Glenna Reichert",
    "username": "Delphine",
    "email": "Chaim_McDermott@dana.io",
    "address": {
      "street": "Dayna Park",
      "suite": "Suite 449",
      "city": "Bartholomebury",
      "zipcode": "76495-3109",
      "geo": {
        "lat": "24.6463",
        "lng": "-168.8889"
      }
    },
    "phone": "(775)976-6794 x41206",
    "website": "conrad.com",
    "company": {
      "name": "Yost and Sons",
      "catchPhrase": "Switchable contextually-based project",
      "bs": "aggregate real-time technologies"
    }
  },
  {
    "id": 10,
    "name": "Clementina DuBuque",
    "username": "Moriah.Stanton",
    "email": "Rey.Padberg@karina.biz",
    "address": {
      "street": "Kattie Turnpike",
      "suite": "Suite 198",
      "city": "Lebsackbury",
      "zipcode": "31428-2261",
      "geo": {
        "lat": "-38.2386",
        "lng": "57.2232"
      }
    },
    "phone": "024-648-3804",
    "website": "ambrose.net",
    "company": {
      "name": "Hoeger LLC",
      "catchPhrase": "Centralized empowering task-force",
      "bs": "target end-to-end models"
    }
  }
]
```

### Анализ
Content-Type: application/json; charset=utf-8
Тип данных: JSON-массив
Размер тела: 5645 символов

## POST: добавление пользователя
Запрос: POST https://jsonplaceholder.typicode.com/users

Отправленные данные:
```json
{
  "name": "Иван Петров",
  "username": "ivanp",
  "email": "ivan@example.com"
}
```

### Статус-код
201 Created (ожидался 201): проверка пройдена

### Заголовки ответа
```
Connection: keep-alive
access-control-allow-credentials: true
access-control-expose-headers: Location
pragma: no-cache
vary: Origin, X-HTTP-Method-Override, Accept-Encoding
x-content-type-options: nosniff
x-ratelimit-limit: 3600000
x-ratelimit-remaining: 3599998
x-ratelimit-reset: 1797961148
cf-cache-status: DYNAMIC
Server-Timing: cfCacheStatus;desc="DYNAMIC", cfEdge;dur=54,cfOrigin;dur=255
Report-To: {"group":"cf-nel","max_age":604800,"endpoints":[{"url":"https://a.nel.cloudflare.com/report/v4?s=3T6o8%2Brl3SPz4RVqyXkCJz8Ah%2Bsr3wJwVfIHOXUZjE5KYNvayXHvUgtU87Go9ePFyXMKNapSsY50w71N0qSVBzy8k7jtrlgglyXUpjAcwBAs5tFu9DKfWffPhkrFKFUL%2BrVixacbgMDXoXmftuPd"}]}
Nel: {"report_to":"cf-nel","success_fraction":0.0,"max_age":604800}
CF-RAY: a6e090f588c3f18a-AMS
alt-svc: h3=":443"; ma=86400
Cache-Control: no-cache
Date: Tue, 22 Dec 2026 16:40:05 GMT
ETag: W/"67-sCAeoPFxxei7FxoSpg2p3/NuNyY"
Location: https://jsonplaceholder.typicode.com/users/11
Server: cloudflare
X-Powered-By: Express
Content-Length: 103
Content-Type: application/json; charset=utf-8
Expires: -1
```

### Тело ответа
```json
{
  "name": "Иван Петров",
  "username": "ivanp",
  "email": "ivan@example.com",
  "id": 11
}
```

### Анализ
Content-Type: application/json; charset=utf-8
Тип данных: JSON-объект
Размер тела: 93 символов

Примечание: сервис имитирует создание записи и не сохраняет её.
