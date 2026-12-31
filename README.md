# Proportional Inflation 1.0.1

If you enjoy what you see here and would like to support me, you can use these links to donate to me: [Ko-fi](https://ko-fi.com/lnrwk), [Buy Me a Coffee](https://buymeacoffee.com/loonerwikif), or [PayPal](https://paypal.me/loonerwikisupport). Thank you for your consideration, and I do hope you enjoy what I did.

<p align="center">
  <img src="Wiki%20tan%20Money.webp" alt="Wiki-tan with money" width="256">
</p>

**Contact LoonerWiki:** [GitHub](https://github.com/LoonerWiki) · [X](https://x.com/loonerwiki) · [Bluesky](https://bsky.app/profile/loonerwiki.bsky.social) · [Telegram channel](https://t.me/loonerwiki) · Discord: `loonerwiki`

Use the **magic wand** on a balloon to make it unbreakable, then keep pumping past 100%. For every extra 1% of fill, you get 1% more gas per stroke. The multiplier updates with every stroke or partial stroke, including continuous air and helium flow.

| Fill before pumping | Gas delivered relative to the normal rate |
| --- | --- |
| Up to 100% | 1× |
| 101% | 1.01× |
| 150% | 1.5× |
| 200% | 2× |
| 500% | 5× |

The gauge still hovers around 100% when enchanted. The plugin measures fill from the gas inside the balloon, using the game's empty and full volumes. The balloon can take time to expand, especially in a confined space. Deflating back to 100% or below restores normal pumping. Turning off popping in the game options alone still leaves the normal 100% limit in place.

## Install or remove

With the game closed, put `ProportionalInflation.dll` in the `BepInEx/plugins/` folder used by your modded launcher. Start the game through that launcher. This plugin runs independently of Custom Balloons and Necked Heart. To remove it, close the game and take just `ProportionalInflation.dll` out of the plugins folder.

Tested with the Linux x86-64 Mono build of Balloon Pump Simulator, Unity 6000.5.4f1 and BepInEx 5.4.23.6.
