# What Treat Jar costs per 1,000 users, and what it could raise

Checked December 30, 2026. All amounts are US dollars per month. "Users" means people who visit in a month.

## The short version

| Per 1,000 visitors a month | Cautious | If people give as often as at animal charities |
|---|---:|---:|
| Visitors who give | 0.5% (assumed) | 1.3% (published) |
| Gifts of $10 (the middle button averages $9.56) | 5 = **$50** | 13 = **$130** |
| Card fees (2.9% + 30¢ a gift) | −$2.95 | −$7.67 |
| Hosting | −$13.14 | −$13.14 |
| Running the model | $0 | $0 |
| **Left for the pets** | **$33.91** | **$109.19** |

Two gifts of $10 per 1,000 visitors would cover the hosting. These are estimates, not results: Treat Jar has taken no
real gifts, and a new site may do worse than either column.

The study behind the 1.3% found $0.94 raised per visitor, which would be $940 per 1,000. That isn't used here: it works
out to about $72 a gift, and the buttons on Treat Jar's sample pages only go up to $28.

Hosting is one flat price, so it shrinks per person as more people come:

| Visitors a month | Hosting per 1,000 visitors |
|---:|---:|
| 1,000 | $13.14 |
| 5,000 | $2.63 |
| 10,000 | $1.31 |

## Who pays

- **Card fees** come out of each gift.
- **Hosting** would be covered by whoever runs Treat Jar at first. An optional "add $1 to help run Treat Jar" could take
  over later, but not at 1,000 visitors: if 1.3% give and one in four of them adds the dollar, it takes about 4,000
  visitors a month to cover $13.

## What was measured

- **Work per page:** 3 to 6 thousandths of a second of processor time, on a 2010-era desktop PC with the app in live mode.
  That includes the rescue's page, where the model runs.
- **Memory:** about 100 MB while busy.
- **Page size:** 2 to 14 KB compressed, plus about 10 KB of styles, scripts and drawings on a first visit.

At 10 pages each, 1,000 visitors need about a minute of processor time in the whole month on that PC. Azure's processor will
differ, but there is plenty of room, so one small server should do for all the visitor numbers above.

## What it's priced on

- **Hosting:** Azure App Service, Basic B1 on Linux, Central US: $0.018 an hour, or $13.14 for 730 hours
  ([Azure's price list](https://prices.azure.com/api/retail/prices)). Today Treat Jar shares a server that was already
  being paid for, so running it adds nothing.
- **The model:** a table of 87 numbers added up inside the web app. No AI service, no graphics card, no charge per use.
- **Sending pages:** Azure's first 100 GB a month are free
  ([bandwidth prices](https://azure.microsoft.com/en-us/pricing/details/bandwidth/)). If each visitor loaded 5 MB, mostly
  photos (the app shrinks each one to about half a megabyte), 1,000 visitors would use about 5 GB.
  The free amount is shared by everything on the same Azure account. After that it's $0.087 a GB.
- **Card fees:** Stripe's standard US rate, 2.9% + 30¢ ([pricing](https://stripe.com/pricing)). Registered nonprofits may
  be able to get a lower rate. This estimate doesn't count on it.
- **Paying rescues directly:** no extra platform fee if Stripe bills each rescue for its own card fees. If Treat Jar
  handled the pricing instead, it would be $2 a month for each rescue paid, plus 0.25% + 25¢ a payout
  ([Stripe Connect](https://stripe.com/connect/pricing)).
- **Giving:** in 2025, 1.3% of visitors to wildlife and animal welfare charities' websites gave, worth $0.94 per
  visitor. Both count everyone who visited, including people who came for other reasons
  ([M+R Benchmarks 2026](https://mrbenchmarks.com/website-performance/), pages 108 and 109 of the PDF).

## What isn't counted

- **People's time**, above all checking rescues and answering reports. That would be the biggest real cost.
- **Saving things for good.** The demo keeps everything in memory. A real version needs a small database, photo storage
  and backups.
- **Refunds and disputed payments.**
- **Finding visitors.** This assumes rescues share their own pages and print the QR cards, with no paid ads.
- **Monthly gifts that carry on.** Only the first month is counted, so the gifts may be a little low here.
