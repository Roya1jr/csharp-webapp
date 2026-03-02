<script lang="ts">
    import { navigate } from "../router";

    const isAuth = () => !!localStorage.getItem("token");

    if (!isAuth()) navigate("/login");
</script>

{#if isAuth()}
    <slot />
{/if}
