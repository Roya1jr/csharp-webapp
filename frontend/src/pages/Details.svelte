<script>
    import AuthGuard from "../lib/Auth.svelte";
    import { onMount } from "svelte";
    import { navigate } from "../router.js";

    let user = { name: "", surname: "", email: "" };
    let loading = true;
    let updating = false;

    let editForm = { name: "", surname: "", email: "" };

    onMount(async () => {
        await fetchUserData();
    });

    async function fetchUserData() {
        const token = localStorage.getItem("token");
        try {
            const res = await fetch("/api/user", {
                headers: { Authorization: `Bearer ${token}` },
            });
            if (res.ok) {
                user = await res.json();
                editForm = { ...user };
            } else if (res.status === 401) {
                navigate("/login");
            }
        } catch (err) {
            console.error("API Error:", err);
        } finally {
            loading = false;
        }
    }

    function handleLogout() {
        localStorage.removeItem("token");
        navigate("/login");
    }

    function showModal() {
        const modal = document.getElementById("update_modal");
        if (modal instanceof HTMLDialogElement) {
            editForm = { ...user };
            modal.showModal();
        }
    }

    async function handleUpdate() {
        updating = true;
        const token = localStorage.getItem("token");

        try {
            const res = await fetch("", {
                method: "PATCH",
                headers: {
                    "Content-Type": "application/json",
                    Authorization: `Bearer ${token}`,
                },
                body: JSON.stringify(editForm),
            });

            if (!res.ok) {
                alert("Update failed. Please try again.");
                return;
            }

            let userdata = await res.json();
            user = { ...userdata };

            const modal = document.getElementById("update_modal");
            if (modal instanceof HTMLDialogElement) {
                modal.close();
            }
        } catch (error) {
            console.error("Update error:", error);
            alert("Failed to update user.");
        } finally {
            updating = false;
        }
    }
</script>

<AuthGuard>
    <div class="grid min-h-screen place-items-center bg-base-300 p-4">
        {#if loading}
            <div class="loading loading-dots loading-xl"></div>
        {:else}
            <div
                class="card w-full max-w-lg bg-base-100 shadow-2xl overflow-hidden"
            >
                <div
                    class="bg-primary p-6 text-primary-content grid grid-cols-2 items-center"
                >
                    <h2 class="text-2xl font-bold uppercase tracking-widest">
                        Account
                    </h2>
                    <button
                        on:click={handleLogout}
                        class="btn btn-sm btn-ghost border-white/20 justify-self-end"
                    >
                        Sign Out
                    </button>
                </div>

                <div class="card-body p-0">
                    <div
                        class="grid grid-cols-1 md:grid-cols-2 gap-px bg-base-300"
                    >
                        <div class="bg-base-100 p-6 grid gap-1">
                            <span
                                class="text-xs font-black text-primary uppercase"
                                >First Name</span
                            >
                            <span class="text-xl">{user.name}</span>
                        </div>
                        <div
                            class="bg-base-100 p-6 grid gap-1 border-t md:border-t-0 md:border-l border-base-300"
                        >
                            <span
                                class="text-xs font-black text-primary uppercase"
                                >Last Name</span
                            >
                            <span class="text-xl">{user.surname}</span>
                        </div>
                        <div
                            class="bg-base-100 p-6 grid gap-1 col-span-1 md:col-span-2 border-t border-base-300"
                        >
                            <span
                                class="text-xs font-black text-primary uppercase"
                                >Email Address</span
                            >
                            <span class="text-xl font-mono text-secondary"
                                >{user.email}</span
                            >
                        </div>
                    </div>

                    <div class="p-6 bg-base-100 border-t border-base-300 grid">
                        <button
                            on:click={showModal}
                            class="btn btn-block btn-outline btn-primary uppercase tracking-widest"
                        >
                            Update Details
                        </button>
                    </div>
                </div>
            </div>
        {/if}
    </div>

    <dialog id="update_modal" class="modal modal-bottom sm:modal-middle">
        <div
            class="modal-box p-0 max-w-lg bg-base-100 overflow-hidden border-none"
        >
            <div class="bg-secondary p-6 text-secondary-content">
                <h2 class="text-2xl font-bold uppercase tracking-widest">
                    Update Profile
                </h2>
                <p class="text-xs opacity-80 uppercase font-black mt-1">
                    Modify your account information
                </p>
            </div>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-px bg-base-300">
                <div class="bg-base-100 p-6 grid gap-1">
                    <span class="text-xs font-black text-primary uppercase"
                        >First Name</span
                    >
                    <input
                        bind:value={editForm.name}
                        type="text"
                        class="input input-ghost p-0 text-xl focus:outline-none focus:text-secondary h-auto"
                    />
                </div>
                <div
                    class="bg-base-100 p-6 grid gap-1 border-t md:border-t-0 md:border-l border-base-300"
                >
                    <span class="text-xs font-black text-primary uppercase"
                        >Last Name</span
                    >
                    <input
                        bind:value={editForm.surname}
                        type="text"
                        class="input input-ghost p-0 text-xl focus:outline-none focus:text-secondary h-auto"
                    />
                </div>
                <div
                    class="bg-base-100 p-6 grid gap-1 col-span-1 md:col-span-2 border-t border-base-300"
                >
                    <span class="text-xs font-black text-primary uppercase"
                        >Email Address</span
                    >
                    <input
                        bind:value={editForm.email}
                        type="email"
                        class="input input-ghost p-0 text-xl focus:outline-none focus:text-secondary h-auto"
                    />
                </div>
            </div>

            <div
                class="p-6 bg-base-100 border-t border-base-300 grid grid-cols-3 gap-3"
            >
                <form method="dialog" class="col-span-1">
                    <button
                        class="btn btn-block btn-ghost uppercase tracking-widest"
                        >Cancel</button
                    >
                </form>
                <button
                    on:click={handleUpdate}
                    class="btn btn-primary col-span-2 uppercase tracking-widest"
                    disabled={updating}
                >
                    {#if updating}<span
                            class="loading loading-spinner loading-xl"
                        ></span>{/if}
                    Save Changes
                </button>
            </div>
        </div>
        <form method="dialog" class="modal-backdrop">
            <button>close</button>
        </form>
    </dialog>
</AuthGuard>
