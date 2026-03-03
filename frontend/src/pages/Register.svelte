<script>
    import { navigate } from "../router";

    let email = "";
    let password = "";
    let name = "";
    let surname = "";

    let errorMessage = "";
    let isLoading = false;

    async function handleRegister() {
        if (isLoading) return;
        isLoading = true;

        errorMessage = "";

        if (
            !name.trim() ||
            !surname.trim() ||
            !email.trim() ||
            !password.trim()
        ) {
            errorMessage = "Please fill in all fields.";
            autoClearError();
            isLoading = false;
            return;
        }

        try {
            const res = await fetch("/api/register", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ name, surname, email, password }),
            });

            let data = null;

            try {
                data = await res.json();
            } catch {
                data = {};
            }

            if (res.ok) {
                localStorage.setItem("token", data.token);
                navigate("/profile");
            } else {
                errorMessage =
                    data.message || "Registration failed. Please try again.";
                autoClearError();
            }
        } catch (err) {
            errorMessage = "Service unavailable. Check your connection.";
            autoClearError();
        } finally {
            isLoading = false;
        }
    }

    function autoClearError() {
        setTimeout(() => {
            errorMessage = "";
        }, 4000);
    }
</script>

{#if errorMessage}
    <div class="toast toast-top toast-center z-100">
        <div class="alert alert-error shadow-lg flex items-center gap-3">
            <svg
                xmlns="http://www.w3.org/2000/svg"
                class="stroke-current shrink-0 h-6 w-6"
                fill="none"
                viewBox="0 0 24 24"
                ><path
                    stroke-linecap="round"
                    stroke-linejoin="round"
                    stroke-width="2"
                    d="M10 14l2-2m0 0l2-2m-2 2l-2-2m2 2l2 2m7-2a9 9 0 11-18 0 9 9 0 0118 0z"
                /></svg
            >
            <span class="text-sm font-bold uppercase tracking-wide"
                >{errorMessage}</span
            >
        </div>
    </div>
{/if}

<div class="grid min-h-screen lg:grid-cols-2 bg-base-300">
    <div
        class="hidden lg:grid place-items-center bg-primary text-primary-content p-12"
    >
        <div>
            <h1 class="text-6xl font-bold mb-6 tracking-tighter">Join Us.</h1>
            <p class="text-xl opacity-90 leading-relaxed max-w-md">
                Create an account to access your personalized dashboard and
                real-time data from our C# API.
            </p>
        </div>
    </div>

    <div class="grid place-items-center p-4">
        <div
            class="card w-full max-w-lg bg-base-100 shadow-2xl overflow-hidden"
        >
            <div class="bg-secondary p-6 text-secondary-content">
                <h2 class="text-2xl font-bold uppercase tracking-widest">
                    Register
                </h2>
                <p class="text-xs opacity-80 uppercase font-black mt-1">
                    Start your journey with us today
                </p>
            </div>

            <div class="card-body p-0">
                <div class="grid grid-cols-1 md:grid-cols-2 gap-px bg-base-300">
                    <div class="bg-base-100 p-6 grid gap-1">
                        <span class="text-xs font-black text-primary uppercase"
                            >First Name</span
                        >
                        <input
                            bind:value={name}
                            disabled={isLoading}
                            type="text"
                            placeholder="John"
                            class="input input-ghost p-0 text-xl focus:bg-transparent focus:outline-none focus:text-secondary h-auto transition-colors duration-200"
                        />
                    </div>

                    <div
                        class="bg-base-100 p-6 grid gap-1 border-t md:border-t-0 md:border-l border-base-300"
                    >
                        <span class="text-xs font-black text-primary uppercase"
                            >Last Name</span
                        >
                        <input
                            bind:value={surname}
                            disabled={isLoading}
                            type="text"
                            placeholder="Doe"
                            class="input input-ghost p-0 text-xl focus:bg-transparent focus:outline-none focus:text-secondary h-auto transition-colors duration-200"
                        />
                    </div>

                    <div
                        class="bg-base-100 p-6 grid gap-1 col-span-1 md:col-span-2 border-t border-base-300"
                    >
                        <span class="text-xs font-black text-primary uppercase"
                            >Email Address</span
                        >
                        <input
                            bind:value={email}
                            disabled={isLoading}
                            type="email"
                            placeholder="john@example.com"
                            class="input input-ghost p-0 text-xl focus:bg-transparent focus:outline-none focus:text-secondary h-auto transition-colors duration-200"
                        />
                    </div>

                    <div
                        class="bg-base-100 p-6 grid gap-1 col-span-1 md:col-span-2 border-t border-base-300"
                    >
                        <span class="text-xs font-black text-primary uppercase"
                            >Password</span
                        >
                        <input
                            bind:value={password}
                            disabled={isLoading}
                            type="password"
                            placeholder="••••••••••••"
                            class="input input-ghost p-0 text-xl focus:bg-transparent focus:outline-none focus:text-secondary h-auto transition-colors duration-200"
                        />
                    </div>
                </div>

                <div
                    class="p-6 bg-base-100 border-t border-base-300 grid gap-4"
                >
                    <button
                        on:click|preventDefault={handleRegister}
                        disabled={isLoading}
                        class="btn btn-block btn-outline btn-primary text-lg uppercase tracking-widest min-h-16"
                    >
                        {#if isLoading}
                            <span class="loading loading-spinner text-primary"
                            ></span>
                        {:else}
                            Create Account
                        {/if}
                    </button>

                    <p
                        class="text-center text-xs font-bold uppercase text-base-content/50"
                    >
                        Already have an account?
                        <a
                            href="/login"
                            class="text-primary hover:underline ml-1">Login</a
                        >
                    </p>
                </div>
            </div>
        </div>
    </div>
</div>
