import { createRouter } from "sv-router";
import Login from "./pages/Login.svelte";
import Register from "./pages/Register.svelte";
import Details from "./pages/Details.svelte";

export const { navigate } = createRouter({
  "/": Details,
  "/login": Login,
  "/register": Register,
  "/profile": Details,
});
