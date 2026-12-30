#pragma once
#include <aquarius/detail/asio.hpp>
#include <aquarius/detail/flex_buffer.hpp>
#include <aquarius/error_code.hpp>
#include <aquarius/singleton.hpp>
#include <map>
#include <mutex>

namespace aquarius
{
	namespace detail
	{
		template <typename Session>
		class manager : public singleton<manager<Session>>
		{
		public:
			void push(std::shared_ptr<Session> session_ptr)
			{
				std::lock_guard lk(mutex_);

				sessions_.emplace(session_ptr->uuid(), session_ptr);
			}

			void erase(std::size_t id)
			{
				std::lock_guard lk(mutex_);

				sessions_.erase(id);
			}

			template <typename Message>
			void send(std::size_t id, Message&& msg)
			{
				std::lock_guard lk(mutex_);

				auto iter = sessions_.find(id);
				if (iter == sessions_.end())
				{
					return;
				}

				auto session = iter->second;

				asio::co_spawn(session->get_executor(), [session, message = std::move(msg)]() mutable->asio::awaitable<void>
					{
						flex_buffer buffer{};
						message.commit(buffer);

						using proto_type = typename Session::protocol;
						typename proto_type::raw_header header{};
						header.src = 0;
						header.length = static_cast<uint32_t>(buffer.size());

						std::vector<asio::const_buffer> buffers{};
						buffers.push_back(asio::const_buffer((char*)&header, sizeof(header)));

						buffers.push_back(buffer.data());

						co_await session->async_send(buffers);

					}, asio::detached);

			}

			std::string remote_addr(std::size_t id)
			{
				std::lock_guard lk(mutex_);

				auto iter = sessions_.find(id);
				if (iter == sessions_.end())
				{
					return std::string{};
				}

				return iter->second->remote_address();
			}

			uint32_t remote_addr_u(std::size_t id)
			{
				std::lock_guard lk(mutex_);

				auto iter = sessions_.find(id);
				if (iter == sessions_.end())
				{
					return 0;
				}

				return iter->second->remote_address_u();
			}

			uint16_t remote_port(std::size_t id)
			{
				std::lock_guard lk(mutex_);

				auto iter = sessions_.find(id);
				if (iter == sessions_.end())
				{
					return 0;
				}

				return iter->second->remote_port();
			}

		private:
			std::mutex mutex_;
			std::map<std::size_t, std::shared_ptr<Session>> sessions_;
		};
	} // namespace detail
} // namespace aquarius